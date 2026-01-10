package config

import (
	"os"
	"strconv"
)

type Config struct {
	RabbitMQ RabbitMQConfig
	SMTP     SMTPConfig
	Worker   WorkerConfig
}

type RabbitMQConfig struct {
	URL        string
	Exchange   string
	QueueName  string
	RoutingKey string
}

type SMTPConfig struct {
	Host      string
	Port      int
	Username  string
	Password  string
	FromEmail string
	FromName  string
}

type WorkerConfig struct {
	Count      int
	MaxRetries int
}

func LoadFromEnv() *Config {
	return &Config{
		RabbitMQ: RabbitMQConfig{
			URL:        getEnv("RABBITMQ_URL", "amqp://guest:guest@localhost:5672/"),
			Exchange:   getEnv("RABBITMQ_EXCHANGE", "studim_exchange"),
			QueueName:  getEnv("RABBITMQ_QUEUE", "studim.email.notification"),
			RoutingKey: getEnv("RABBITMQ_ROUTING_KEY", "email.notification"),
		},
		SMTP: SMTPConfig{
			Host:      getEnv("SMTP_HOST", "smtp.gmail.com"),
			Port:      getEnvInt("SMTP_PORT", 587),
			Username:  getEnv("SMTP_USERNAME", ""),
			Password:  getEnv("SMTP_PASSWORD", ""),
			FromEmail: getEnv("SMTP_FROM_EMAIL", "noreply@example.com"),
			FromName:  getEnv("SMTP_FROM_NAME", "Email Service"),
		},
		Worker: WorkerConfig{
			Count:      getEnvInt("WORKER_COUNT", 3),
			MaxRetries: getEnvInt("MAX_RETRIES", 3),
		},
	}
}

func getEnv(key, defaultValue string) string {
	if value := os.Getenv(key); value != "" {
		return value
	}
	return defaultValue
}

func getEnvInt(key string, defaultValue int) int {
	if value := os.Getenv(key); value != "" {
		if intVal, err := strconv.Atoi(value); err == nil {
			return intVal
		}
	}
	return defaultValue
}
