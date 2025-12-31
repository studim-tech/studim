package main

import (
	"encoding/json"
	"fmt"
	"io"
	"net/http"
)

// FetchDockerHubTags retrieves all tags for a specific service repository from Docker Hub
func FetchDockerHubTags(serviceName string) ([]DockerHubTag, error) {
	service := GetServiceByName(serviceName)
	if service == nil {
		return nil, fmt.Errorf("unknown service: %s", serviceName)
	}

	if dockerHubAuthToken == "" {
		return nil, fmt.Errorf("authentication required for private repositories.\n   Set DOCKER_USERNAME and DOCKER_PASSWORD environment variables")
	}

	loginToken, err := GetDockerHubLoginToken()
	if err != nil {
		return nil, fmt.Errorf("failed to authenticate: %w", err)
	}

	return fetchTagsWithToken(service.DockerRepo, loginToken)
}

func fetchTagsWithToken(repo string, token string) ([]DockerHubTag, error) {
	url := fmt.Sprintf("https://hub.docker.com/v2/repositories/%s/tags/?page_size=50", repo)

	req, err := http.NewRequest("GET", url, nil)
	if err != nil {
		return nil, fmt.Errorf("failed to create request: %w", err)
	}

	req.Header.Set("Authorization", "Bearer "+token)

	resp, err := http.DefaultClient.Do(req)
	if err != nil {
		return nil, fmt.Errorf("failed to fetch tags: %w", err)
	}
	defer resp.Body.Close()

	return parseTagsResponse(resp, repo)
}

func parseTagsResponse(resp *http.Response, repo string) ([]DockerHubTag, error) {
	if resp.StatusCode == 404 {
		return nil, fmt.Errorf("repository '%s' not found. Make sure:\n  1. Repository exists on Docker Hub\n  2. You have access to it\n  3. Repository name is correct", repo)
	}

	if resp.StatusCode != http.StatusOK {
		body, _ := io.ReadAll(resp.Body)
		return nil, fmt.Errorf("unexpected status code %d: %s", resp.StatusCode, string(body))
	}

	var result DockerHubResponse
	if err := json.NewDecoder(resp.Body).Decode(&result); err != nil {
		return nil, fmt.Errorf("failed to decode response: %w", err)
	}

	return result.Results, nil
}
