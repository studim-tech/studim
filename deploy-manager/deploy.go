package main

import (
	"bufio"
	"context"
	"fmt"
	"os"
	"os/exec"
	"strings"

	"github.com/docker/docker/api/types/container"
	"github.com/docker/docker/client"
)

// DeployService updates the .env file with the new image tag and redeploys using docker-compose
func DeployService(serviceName string, tag string) error {
	service := GetServiceByName(serviceName)
	if service == nil {
		return fmt.Errorf("unknown service: %s", serviceName)
	}

	fmt.Printf("\n🚀 Deploying %s:%s...\n", service.Name, tag)

	// Update .env file
	if err := updateEnvFile(service, tag); err != nil {
		return fmt.Errorf("failed to update .env file: %w", err)
	}

	// Run docker-compose up for the specific service
	if err := runDockerComposeUp(service.Name); err != nil {
		return fmt.Errorf("failed to deploy with docker-compose: %w", err)
	}

	fmt.Printf("✅ Successfully deployed %s:%s!\n\n", service.Name, tag)
	return nil
}

// updateEnvFile updates the .env file with new image tag
func updateEnvFile(service *Service, tag string) error {
	fmt.Println("📝 Updating .env file...")

	// Read existing .env file
	envVars := make(map[string]string)
	if file, err := os.Open(EnvFile); err == nil {
		defer file.Close()
		scanner := bufio.NewScanner(file)
		for scanner.Scan() {
			line := strings.TrimSpace(scanner.Text())
			if line == "" || strings.HasPrefix(line, "#") {
				continue
			}
			parts := strings.SplitN(line, "=", 2)
			if len(parts) == 2 {
				envVars[parts[0]] = parts[1]
			}
		}
	}

	// Update the tag for this service
	envVars[service.EnvVarTag] = tag
	fullImage := fmt.Sprintf("%s:%s", service.DockerRepo, tag)
	envVars[service.EnvVarImage] = fullImage

	// Write back to .env file
	file, err := os.Create(EnvFile)
	if err != nil {
		return err
	}
	defer file.Close()

	writer := bufio.NewWriter(file)
	for key, value := range envVars {
		fmt.Fprintf(writer, "%s=%s\n", key, value)
	}
	return writer.Flush()
}

// runDockerComposeUp runs docker-compose up for a specific service
func runDockerComposeUp(serviceName string) error {
	fmt.Printf("🐳 Running docker compose up for %s...\n", serviceName)

	cmd := exec.Command("docker", "compose", "-f", DockerComposeFile, "-p", "study-crm", "up", "-d", serviceName)
	cmd.Stdout = os.Stdout
	cmd.Stderr = os.Stderr

	return cmd.Run()
}

// GetCurrentVersions returns the current deployed versions of all services
func GetCurrentVersions() (map[string]string, error) {
	versions := make(map[string]string)

	// Read from .env file
	file, err := os.Open(EnvFile)
	if err != nil {
		// If .env doesn't exist, return empty versions
		return versions, nil
	}
	defer file.Close()

	scanner := bufio.NewScanner(file)
	for scanner.Scan() {
		line := strings.TrimSpace(scanner.Text())
		if line == "" || strings.HasPrefix(line, "#") {
			continue
		}
		parts := strings.SplitN(line, "=", 2)
		if len(parts) == 2 {
			// Check if this is a tag variable
			for _, svc := range Services {
				if parts[0] == svc.EnvVarTag {
					versions[svc.Name] = parts[1]
				}
			}
		}
	}

	return versions, scanner.Err()
}

// GetServiceStatus returns the status of a service from docker-compose
func GetServiceStatus(serviceName string) (string, error) {
	ctx := context.Background()
	cli, err := client.NewClientWithOpts(client.FromEnv, client.WithAPIVersionNegotiation())
	if err != nil {
		return "", err
	}
	defer cli.Close()

	// Get container info
	containers, err := cli.ContainerList(ctx, container.ListOptions{All: true})
	if err != nil {
		return "", err
	}

	// Find container by name pattern (docker-compose creates containers with prefix)
	containerName := "studim_" + serviceName
	for _, c := range containers {
		for _, name := range c.Names {
			if strings.Contains(strings.TrimPrefix(name, "/"), containerName) {
				return c.State, nil
			}
		}
	}

	return "not running", nil
}
