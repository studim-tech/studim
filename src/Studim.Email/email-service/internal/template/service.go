package template

import (
	"bytes"
	"fmt"
	"html/template"
	"os"
	"path/filepath"
	"sync"
)

type Service struct {
	templates map[string]*template.Template
	mu        sync.RWMutex
	path      string
}

func NewService(templatesPath string) (*Service, error) {
	s := &Service{
		templates: make(map[string]*template.Template),
		path:      templatesPath,
	}

	if err := s.loadTemplates(); err != nil {
		return nil, err
	}

	return s, nil
}
func (s *Service) loadTemplates() error {
	files, err := filepath.Glob(filepath.Join(s.path, "*.html"))
	if err != nil {
		return fmt.Errorf("failed to list templates: %w", err)
	}

	if len(files) == 0 {
		return fmt.Errorf("no templates found in %s", s.path)
	}

	for _, file := range files {
		name := filepath.Base(file)
		tmpl, err := template.ParseFiles(file)
		if err != nil {
			return fmt.Errorf("failed to parse template %s: %w", name, err)
		}

		templateName := name[:len(name)-5]
		s.templates[templateName] = tmpl
	}

	return nil
}

func (s *Service) Render(templateName string, variables map[string]interface{}) (string, error) {
	s.mu.RLock()
	tmpl, exists := s.templates[templateName]
	s.mu.RUnlock()

	if !exists {
		return "", fmt.Errorf("template '%s' not found", templateName)
	}

	var buf bytes.Buffer
	if err := tmpl.Execute(&buf, variables); err != nil {
		return "", fmt.Errorf("failed to render template '%s': %w", templateName, err)
	}

	return buf.String(), nil
}

func (s *Service) Exists(templateName string) bool {
	s.mu.RLock()
	defer s.mu.RUnlock()
	_, exists := s.templates[templateName]
	return exists
}
func (s *Service) ListTemplates() []string {
	s.mu.RLock()
	defer s.mu.RUnlock()

	names := make([]string, 0, len(s.templates))
	for name := range s.templates {
		names = append(names, name)
	}
	return names
}

func GetDefaultPath() string {
	if path := os.Getenv("TEMPLATES_PATH"); path != "" {
		return path
	}
	return "/root/templates"
}
