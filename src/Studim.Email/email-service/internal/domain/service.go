package domain

import "context"

type EmailService interface {
	SendEmail(ctx context.Context, email EmailMessage) error
}

type MessageConsumer interface {
	Start(ctx context.Context) error
	Close() error
}
