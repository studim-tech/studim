package app

import (
	"context"
	"log"
	"os"
	"os/signal"
	"syscall"

	"email-service/internal/config"
	"email-service/internal/email"
	"email-service/internal/queue"
	"email-service/internal/template"
)

type App struct {
	cfg      *config.Config
	consumer *queue.Consumer
}

func New() *App {
	cfg := config.LoadFromEnv()

	log.Println("Email Microservice Starting...")
	log.Printf("SMTP: %s:%d", cfg.SMTP.Host, cfg.SMTP.Port)
	log.Printf("RabbitMQ: %s", cfg.RabbitMQ.URL)
	log.Printf("Workers: %d", cfg.Worker.Count)

	templatesPath := template.GetDefaultPath()
	templateService, err := template.NewService(templatesPath)
	if err != nil {
		log.Printf("Template service initialization failed: %v", err)
		log.Printf("Templates will be disabled, using direct HTML only")
		templateService = nil
	} else {
		templates := templateService.ListTemplates()
		log.Printf("Loaded %d templates: %v", len(templates), templates)
	}

	emailService := email.NewService(&cfg.SMTP, templateService)
	consumer := queue.NewConsumer(&cfg.RabbitMQ, &cfg.Worker, emailService)

	return &App{
		cfg:      cfg,
		consumer: consumer,
	}
}

func (a *App) Run() error {
	if err := a.consumer.Connect(); err != nil {
		return err
	}
	defer a.consumer.Close()

	ctx, cancel := context.WithCancel(context.Background())
	defer cancel()

	errChan := make(chan error, 1)
	go func() {
		errChan <- a.consumer.Start(ctx)
	}()

	sigChan := make(chan os.Signal, 1)
	signal.Notify(sigChan, os.Interrupt, syscall.SIGTERM)

	select {
	case err := <-errChan:
		return err
	case <-sigChan:
		log.Println("Shutting down gracefully...")
		cancel()
		return nil
	}
}
