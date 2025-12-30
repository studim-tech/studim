package main

import (
	"context"
	"fmt"
	"io"
	"log"
	"os"
	"strings"
	"time"

	"github.com/docker/docker/api/types"
	"github.com/docker/docker/api/types/container"
	"github.com/docker/docker/api/types/image"
	"github.com/docker/docker/client"
	"github.com/docker/go-connections/nat"
)

// DeployContainer pulls a Docker image and deploys it as a container
func DeployContainer(ctx context.Context, cli *client.Client, imageName string) error {
	fmt.Printf("\n🚀 Deploying %s...\n", imageName)

	if err := pullImage(ctx, cli, imageName); err != nil {
		return err
	}

	if err := stopAndRemoveContainer(ctx, cli); err != nil {
		return err
	}

	if err := createAndStartContainer(ctx, cli, imageName); err != nil {
		return err
	}

	fmt.Printf("\n✅ Successfully deployed %s!\n", imageName)
	fmt.Printf("🌐 Frontend is now running on http://localhost:%s\n\n", ContainerPort)
	return nil
}

func pullImage(ctx context.Context, cli *client.Client, imageName string) error {
	fmt.Println("📥 Pulling image from Docker Hub...")

	pullOptions := image.PullOptions{}
	if dockerHubAuthToken != "" {
		pullOptions.RegistryAuth = dockerHubAuthToken
	}

	reader, err := cli.ImagePull(ctx, imageName, pullOptions)
	if err != nil {
		return fmt.Errorf("failed to pull image: %w", err)
	}
	defer reader.Close()

	io.Copy(os.Stdout, reader)
	return nil
}

func stopAndRemoveContainer(ctx context.Context, cli *client.Client) error {
	fmt.Println("\n🛑 Stopping existing container...")

	// First, try to find the container by name
	containers, err := cli.ContainerList(ctx, container.ListOptions{All: true})
	if err != nil {
		return fmt.Errorf("failed to list containers: %w", err)
	}

	var containerID string
	for _, c := range containers {
		for _, name := range c.Names {
			if strings.TrimPrefix(name, "/") == ContainerName {
				containerID = c.ID
				break
			}
		}
		if containerID != "" {
			break
		}
	}

	if containerID != "" {
		// Force stop
		timeout := 10
		if err := cli.ContainerStop(ctx, containerID, container.StopOptions{Timeout: &timeout}); err != nil {
			fmt.Printf("Warning: Could not stop container: %v\n", err)
		}

		// Force remove
		if err := cli.ContainerRemove(ctx, containerID, container.RemoveOptions{Force: true}); err != nil {
			return fmt.Errorf("failed to remove container: %w", err)
		}
		fmt.Printf("✅ Removed container %s\n", containerID[:12])
	} else {
		fmt.Println("No existing container found")
	}

	return nil
}

func createAndStartContainer(ctx context.Context, cli *client.Client, imageName string) error {
	fmt.Println("🔧 Creating new container...")

	port, err := nat.NewPort("tcp", "80")
	if err != nil {
		return fmt.Errorf("failed to create port: %w", err)
	}

	resp, err := cli.ContainerCreate(ctx, &container.Config{
		Image: imageName,
		ExposedPorts: nat.PortSet{
			port: struct{}{},
		},
	}, &container.HostConfig{
		PortBindings: nat.PortMap{
			port: []nat.PortBinding{
				{HostIP: "0.0.0.0", HostPort: ContainerPort},
			},
		},
		RestartPolicy: container.RestartPolicy{
			Name: "unless-stopped",
		},
	}, nil, nil, ContainerName)

	if err != nil {
		return fmt.Errorf("failed to create container: %w", err)
	}

	fmt.Println("▶️  Starting container...")
	if err := cli.ContainerStart(ctx, resp.ID, container.StartOptions{}); err != nil {
		return fmt.Errorf("failed to start container: %w", err)
	}

	return nil
}

// CheckCurrentVersion displays information about the currently running container
func CheckCurrentVersion(ctx context.Context, cli *client.Client) error {
	fmt.Println("\n🔍 Checking current deployment...")

	containers, err := cli.ContainerList(ctx, container.ListOptions{All: true})
	if err != nil {
		return fmt.Errorf("failed to list containers: %w", err)
	}

	for _, c := range containers {
		if containerMatchesName(c.Names) {
			displayContainerInfo(c)
			return nil
		}
	}

	fmt.Printf("⚠️  Container '%s' not found\n\n", ContainerName)
	return nil
}

func containerMatchesName(names []string) bool {
	for _, name := range names {
		if strings.TrimPrefix(name, "/") == ContainerName {
			return true
		}
	}
	return false
}

func displayContainerInfo(c types.Container) {
	status := c.State
	if status == "running" {
		status = "✅ " + status
	} else {
		status = "⚠️  " + status
	}

	fmt.Printf("\nContainer: %s\n", ContainerName)
	fmt.Printf("Image:     %s\n", c.Image)
	fmt.Printf("Status:    %s\n", status)
	fmt.Printf("Created:   %s\n\n", time.Unix(c.Created, 0).Format(time.RFC1123))
} // ListTags displays all available tags from Docker Hub
func ListTags() {
	fmt.Println("\nFetching available tags from Docker Hub...")

	tags, err := FetchDockerHubTags()
	if err != nil {
		log.Printf("Error fetching tags: %v", err)
		return
	}

	if len(tags) == 0 {
		fmt.Println("No tags found")
		return
	}

	fmt.Println("\nAvailable tags:")
	for _, tag := range tags {
		fmt.Printf("  - %s (Updated: %s)\n", tag.Name, FormatTime(tag.LastUpdated))
	}
	fmt.Println()
}
