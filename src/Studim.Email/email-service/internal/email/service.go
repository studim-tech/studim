package email

import (
	"context"
	"fmt"
	"net/smtp"
	"time"

	"email-service/internal/config"
	"email-service/internal/domain"
	"email-service/internal/template"
)

type Service struct {
	cfg             *config.SMTPConfig
	templateService *template.Service
}

func NewService(cfg *config.SMTPConfig, templateService *template.Service) *Service {
	return &Service{
		cfg:             cfg,
		templateService: templateService,
	}
}

func (s *Service) SendEmail(ctx context.Context, email domain.EmailMessage) error {
	fromEmail := email.FromEmail
	if fromEmail == "" {
		fromEmail = s.cfg.FromEmail
	}

	fromName := email.FromName
	if fromName == "" {
		fromName = s.cfg.FromName
	}

	// Render template if template_name is provided
	htmlBody := email.HtmlBody
	if email.TemplateName != "" {
		rendered, err := s.templateService.Render(email.TemplateName, email.Variables)
		if err != nil {
			return fmt.Errorf("template rendering failed: %w", err)
		}
		htmlBody = rendered
	}

	message := s.buildEmailMessage(email, htmlBody, fromEmail, fromName)
	addr := fmt.Sprintf("%s:%d", s.cfg.Host, s.cfg.Port)

	// Use auth only if username is provided
	var auth smtp.Auth
	if s.cfg.Username != "" {
		auth = smtp.PlainAuth("", s.cfg.Username, s.cfg.Password, s.cfg.Host)
	}

	return smtp.SendMail(addr, auth, fromEmail, []string{email.To}, []byte(message))
}

func (s *Service) buildEmailMessage(email domain.EmailMessage, htmlBody, fromEmail, fromName string) string {
	from := fmt.Sprintf("%s <%s>", fromName, fromEmail)

	headers := make(map[string]string)
	headers["From"] = from
	headers["To"] = email.To
	headers["Subject"] = email.Subject
	headers["MIME-Version"] = "1.0"
	headers["Content-Type"] = "text/html; charset=UTF-8"
	headers["Date"] = time.Now().Format(time.RFC1123Z)

	if email.MessageID != "" {
		headers["Message-ID"] = email.MessageID
	}
	if email.ReplyTo != "" {
		headers["Reply-To"] = email.ReplyTo
	}

	for key, value := range email.Headers {
		headers[key] = value
	}

	var message string
	for key, value := range headers {
		message += fmt.Sprintf("%s: %s\r\n", key, value)
	}
	message += "\r\n"

	if htmlBody != "" {
		message += htmlBody
	} else if email.PlainBody != "" {
		message += email.PlainBody
	}

	return message
}
