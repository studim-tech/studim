package queue

import (
	"context"
	"encoding/json"
	"log"
	"time"

	"email-service/internal/config"
	"email-service/internal/domain"

	"github.com/streadway/amqp"
)

type Consumer struct {
	cfg          *config.RabbitMQConfig
	workerCfg    *config.WorkerConfig
	emailService domain.EmailService
	conn         *amqp.Connection
	channel      *amqp.Channel
}

func NewConsumer(
	cfg *config.RabbitMQConfig,
	workerCfg *config.WorkerConfig,
	emailService domain.EmailService,
) *Consumer {
	return &Consumer{
		cfg:          cfg,
		workerCfg:    workerCfg,
		emailService: emailService,
	}
}

func (c *Consumer) Connect() error {
	var err error

	for attempt := 1; attempt <= 10; attempt++ {
		c.conn, err = amqp.Dial(c.cfg.URL)
		if err == nil {
			c.channel, err = c.conn.Channel()
			if err == nil {
				return c.declareQueue()
			}
		}
		log.Printf("Connecting to RabbitMQ (attempt %d/10)...", attempt)
		time.Sleep(3 * time.Second)
	}

	return err
}

func (c *Consumer) Start(ctx context.Context) error {
	msgs, err := c.channel.Consume(
		c.cfg.QueueName,
		"",
		false,
		false,
		false,
		false,
		nil,
	)
	if err != nil {
		return err
	}

	log.Println("Consumer started. Waiting for messages...")

	for {
		select {
		case <-ctx.Done():
			log.Println("Context cancelled, stopping consumer...")
			return ctx.Err()
		case msg, ok := <-msgs:
			if !ok {
				return nil
			}
			c.handleMessage(ctx, msg)
		}
	}
}

func (c *Consumer) Close() error {
	if c.channel != nil {
		c.channel.Close()
	}
	if c.conn != nil {
		return c.conn.Close()
	}
	return nil
}

func (c *Consumer) declareQueue() error {
	err := c.channel.ExchangeDeclare(
		c.cfg.Exchange,
		"topic",
		true,
		false,
		false,
		false,
		nil,
	)
	if err != nil {
		return err
	}

	_, err = c.channel.QueueDeclare(
		c.cfg.QueueName,
		true,
		false,
		false,
		false,
		nil,
	)
	if err != nil {
		return err
	}

	err = c.channel.QueueBind(
		c.cfg.QueueName,
		c.cfg.RoutingKey,
		c.cfg.Exchange,
		false,
		nil,
	)
	if err != nil {
		return err
	}

	return c.channel.Qos(c.workerCfg.Count, 0, false)
}

func (c *Consumer) handleMessage(ctx context.Context, msg amqp.Delivery) {
	var notification domain.NotificationMessage

	if err := json.Unmarshal(msg.Body, &notification); err != nil {
		log.Printf("Invalid message format: %v", err)
		msg.Nack(false, false)
		return
	}

	config := domain.GetNotificationConfig(notification.Type)
	if config == nil {
		log.Printf("Unknown notification type: %s", notification.Type)
		msg.Nack(false, false)
		return
	}

	email := domain.EmailMessage{
		To:           notification.Email,
		Subject:      config.Subject,
		TemplateName: config.TemplateName,
		Variables:    notification.Data,
	}

	if err := c.sendWithRetry(ctx, email); err != nil {
		log.Printf("Failed to send email: %v", err)
		c.handleFailure(msg, notification)
		return
	}

	log.Printf("Email sent successfully to %s", notification.Email)
	msg.Ack(false)
}

func (c *Consumer) sendWithRetry(ctx context.Context, email domain.EmailMessage) error {
	var lastErr error

	for attempt := 1; attempt <= c.workerCfg.MaxRetries; attempt++ {
		err := c.emailService.SendEmail(ctx, email)
		if err == nil {
			return nil
		}

		lastErr = err
		if attempt < c.workerCfg.MaxRetries {
			time.Sleep(time.Duration(attempt) * 2 * time.Second)
		}
	}

	return lastErr
}

func (c *Consumer) handleFailure(msg amqp.Delivery, notification domain.NotificationMessage) {
	retryCount := getRetryCount(msg)

	if retryCount < c.workerCfg.MaxRetries {
		log.Printf("Requeuing message (retry %d/%d)", retryCount+1, c.workerCfg.MaxRetries)
		msg.Nack(false, true)
	} else {
		log.Printf("Max retries exceeded for notification to %s", notification.Email)
		msg.Nack(false, false)
	}
}

func getRetryCount(msg amqp.Delivery) int {
	if msg.Headers == nil {
		return 0
	}
	if count, ok := msg.Headers["x-retry-count"].(int32); ok {
		return int(count)
	}
	return 0
}
