package main

// DockerHubTag represents a tag in a Docker Hub repository
type DockerHubTag struct {
	Name        string `json:"name"`
	LastUpdated string `json:"last_updated"`
}

// DockerHubResponse represents the response from Docker Hub tags API
type DockerHubResponse struct {
	Count   int            `json:"count"`
	Results []DockerHubTag `json:"results"`
}

// DockerHubLoginResponse represents the response from Docker Hub login API
type DockerHubLoginResponse struct {
	Token string `json:"token"`
}
