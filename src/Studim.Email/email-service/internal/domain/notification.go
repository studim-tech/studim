package domain

import "strings"

type NotificationType string

const (
	NotificationTypeInvitation NotificationType = "INVITATION"
)

type NotificationMessage struct {
	Email      string                 `json:"email"`
	Type       string                 `json:"type"`
	OccurredAt string                 `json:"occurredAt"`
	Data       map[string]interface{} `json:"data"`
}

type NotificationConfig struct {
	TemplateName string
	Subject      string
}

func GetNotificationConfig(notifType string) *NotificationConfig {
	// Normalize to uppercase for matching
	normalizedType := NotificationType(strings.ToUpper(notifType))
	
	configs := map[NotificationType]*NotificationConfig{
		NotificationTypeInvitation: {
			TemplateName: "studim-welcome-ua",
			Subject:      "Вітаємо в Studim! Завершіть реєстрацію",
		},
	}

	return configs[normalizedType]
}
