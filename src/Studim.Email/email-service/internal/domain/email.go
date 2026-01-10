package domain

type EmailMessage struct {
	To           string                 `json:"to"`
	Subject      string                 `json:"subject"`
	HtmlBody     string                 `json:"html_body,omitempty"`
	PlainBody    string                 `json:"plain_body,omitempty"`
	TemplateName string                 `json:"template_name,omitempty"`
	Variables    map[string]interface{} `json:"variables,omitempty"`
	FromEmail    string                 `json:"from_email,omitempty"`
	FromName     string                 `json:"from_name,omitempty"`
	ReplyTo      string                 `json:"reply_to,omitempty"`
	Headers      map[string]string      `json:"headers,omitempty"`
	Priority     string                 `json:"priority,omitempty"`
	MessageID    string                 `json:"message_id,omitempty"`
	Attachments  []Attachment           `json:"attachments,omitempty"`
}

type Attachment struct {
	Filename    string `json:"filename"`
	ContentType string `json:"content_type"`
	Content     []byte `json:"content"`
}
