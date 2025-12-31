package main

const (
	// DockerComposeFile is the path to the production docker-compose file
	DockerComposeFile = "/app/docker-compose.prod.yaml"
	// EnvFile is the path to the .env file for docker-compose
	EnvFile = "/app/.env"
)

// Service represents a deployable service
type Service struct {
	Name        string // Service name (e.g., "frontend", "backend")
	DockerRepo  string // Docker Hub repository (e.g., "studim/studim-frontend")
	EnvVarTag   string // Environment variable name for tag (e.g., "FRONTEND_TAG")
	EnvVarImage string // Environment variable name for full image (e.g., "FRONTEND_IMAGE")
}

// Services is the list of all deployable services
var Services = []Service{
	{
		Name:        "frontend",
		DockerRepo:  "studim/studim-frontend",
		EnvVarTag:   "FRONTEND_TAG",
		EnvVarImage: "FRONTEND_IMAGE",
	},
	{
		Name:        "backend",
		DockerRepo:  "studim/studim-backend",
		EnvVarTag:   "BACKEND_TAG",
		EnvVarImage: "BACKEND_IMAGE",
	},
}

// GetServiceByName returns a service by its name
func GetServiceByName(name string) *Service {
	for _, svc := range Services {
		if svc.Name == name {
			return &svc
		}
	}
	return nil
}
