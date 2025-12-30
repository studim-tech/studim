package main

import (
	"encoding/base64"
	"encoding/json"
	"fmt"
	"io"
	"net/http"
	"os"
	"strings"

	"github.com/docker/docker/api/types/registry"
)

var dockerHubAuthToken string

// AuthenticateDockerHub attempts to authenticate with Docker Hub
// It first checks for DOCKER_USERNAME and DOCKER_PASSWORD environment variables,
// then falls back to reading from ~/.docker/config.json
func AuthenticateDockerHub() error {
	// Check for environment variables first (preferred method)
	username := os.Getenv("DOCKER_USERNAME")
	password := os.Getenv("DOCKER_PASSWORD")

	if username != "" && password != "" {
		return setAuthToken(username, password)
	}

	// Fallback to Docker config file
	return authenticateFromConfigFile()
}

func setAuthToken(username, password string) error {
	authConfig := registry.AuthConfig{
		Username: username,
		Password: password,
	}

	authJSON, err := json.Marshal(authConfig)
	if err != nil {
		return fmt.Errorf("could not encode auth: %w", err)
	}

	dockerHubAuthToken = base64.URLEncoding.EncodeToString(authJSON)
	return nil
}

func authenticateFromConfigFile() error {
	configFile := os.Getenv("HOME") + "/.docker/config.json"
	data, err := os.ReadFile(configFile)
	if err != nil {
		return fmt.Errorf("could not read Docker config: %w", err)
	}

	var config struct {
		Auths      map[string]registry.AuthConfig `json:"auths"`
		CredsStore string                         `json:"credsStore"`
	}

	if err := json.Unmarshal(data, &config); err != nil {
		return fmt.Errorf("could not parse Docker config: %w", err)
	}

	// If using credential store, suggest environment variables
	if config.CredsStore != "" {
		return fmt.Errorf("credentials are stored in '%s' credential helper.\n   Set DOCKER_USERNAME and DOCKER_PASSWORD environment variables", config.CredsStore)
	}

	// Look for Docker Hub credentials
	authConfig, found := findDockerHubAuth(config.Auths)
	if !found {
		return fmt.Errorf("no Docker Hub credentials found.\n   Set DOCKER_USERNAME and DOCKER_PASSWORD environment variables")
	}

	return encodeAuthConfig(authConfig)
}

func findDockerHubAuth(auths map[string]registry.AuthConfig) (registry.AuthConfig, bool) {
	for registry, auth := range auths {
		if strings.Contains(registry, "docker.io") || registry == "https://index.docker.io/v1/" {
			// Decode Auth field if present
			if auth.Auth != "" {
				if decoded, err := base64.StdEncoding.DecodeString(auth.Auth); err == nil {
					parts := strings.SplitN(string(decoded), ":", 2)
					if len(parts) == 2 {
						auth.Username = parts[0]
						auth.Password = parts[1]
					}
				}
			}
			return auth, true
		}
	}
	return registry.AuthConfig{}, false
}

func encodeAuthConfig(authConfig registry.AuthConfig) error {
	authJSON, err := json.Marshal(authConfig)
	if err != nil {
		return fmt.Errorf("could not encode auth: %w", err)
	}
	dockerHubAuthToken = base64.URLEncoding.EncodeToString(authJSON)
	return nil
}

// GetDockerHubLoginToken gets a JWT token from Docker Hub's login API
func GetDockerHubLoginToken() (string, error) {
	if dockerHubAuthToken == "" {
		return "", fmt.Errorf("no auth token available")
	}

	authConfig, err := decodeAuthToken()
	if err != nil {
		return "", err
	}

	return loginToDockerHub(authConfig)
}

func decodeAuthToken() (registry.AuthConfig, error) {
	decoded, err := base64.URLEncoding.DecodeString(dockerHubAuthToken)
	if err != nil {
		return registry.AuthConfig{}, err
	}

	var authConfig registry.AuthConfig
	if err := json.Unmarshal(decoded, &authConfig); err != nil {
		return registry.AuthConfig{}, err
	}

	return authConfig, nil
}

func loginToDockerHub(authConfig registry.AuthConfig) (string, error) {
	loginURL := "https://hub.docker.com/v2/users/login"
	loginData := map[string]string{
		"username": authConfig.Username,
		"password": authConfig.Password,
	}

	loginJSON, err := json.Marshal(loginData)
	if err != nil {
		return "", err
	}

	req, err := http.NewRequest("POST", loginURL, strings.NewReader(string(loginJSON)))
	if err != nil {
		return "", err
	}
	req.Header.Set("Content-Type", "application/json")

	resp, err := http.DefaultClient.Do(req)
	if err != nil {
		return "", err
	}
	defer resp.Body.Close()

	if resp.StatusCode != http.StatusOK {
		body, _ := io.ReadAll(resp.Body)
		return "", fmt.Errorf("login failed (status %d): %s", resp.StatusCode, string(body))
	}

	var loginResp DockerHubLoginResponse
	if err := json.NewDecoder(resp.Body).Decode(&loginResp); err != nil {
		return "", err
	}

	return loginResp.Token, nil
}
