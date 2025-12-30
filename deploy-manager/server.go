package main

import (
	"context"
	"encoding/json"
	"fmt"
	"log"
	"net/http"
	"strings"

	"github.com/docker/docker/api/types/container"
	"github.com/docker/docker/client"
)

type DeployRequest struct {
	Tag string `json:"tag"`
}

type CurrentStatus struct {
	Image  string `json:"image"`
	Status string `json:"status"`
}

type TagInfo struct {
	Name    string `json:"name"`
	Updated string `json:"updated"`
}

func startWebServer(port string) {
	http.HandleFunc("/", func(w http.ResponseWriter, r *http.Request) {
		http.ServeFile(w, r, "web/index.html")
	})

	http.HandleFunc("/api/current", handleGetCurrent)
	http.HandleFunc("/api/tags", handleGetTags)
	http.HandleFunc("/api/deploy", handleDeploy)

	addr := ":" + port
	fmt.Printf("🌐 Web UI available at http://localhost%s\n", addr)
	log.Fatal(http.ListenAndServe(addr, nil))
}

func handleGetCurrent(w http.ResponseWriter, r *http.Request) {
	w.Header().Set("Content-Type", "application/json")

	ctx := context.Background()
	cli, err := client.NewClientWithOpts(client.FromEnv, client.WithAPIVersionNegotiation())
	if err != nil {
		http.Error(w, err.Error(), http.StatusInternalServerError)
		return
	}
	defer cli.Close()

	containers, err := cli.ContainerList(ctx, container.ListOptions{All: true})
	if err != nil {
		http.Error(w, err.Error(), http.StatusInternalServerError)
		return
	}

	status := CurrentStatus{}
	for _, c := range containers {
		for _, name := range c.Names {
			if strings.TrimPrefix(name, "/") == ContainerName {
				status.Image = c.Image
				status.Status = c.State
				break
			}
		}
	}

	json.NewEncoder(w).Encode(status)
}

func handleGetTags(w http.ResponseWriter, r *http.Request) {
	w.Header().Set("Content-Type", "application/json")

	tags, err := FetchDockerHubTags()
	if err != nil {
		http.Error(w, err.Error(), http.StatusInternalServerError)
		return
	}

	result := make([]TagInfo, len(tags))
	for i, tag := range tags {
		result[i] = TagInfo{
			Name:    tag.Name,
			Updated: FormatTime(tag.LastUpdated),
		}
	}

	json.NewEncoder(w).Encode(result)
}

func handleDeploy(w http.ResponseWriter, r *http.Request) {
	if r.Method != http.MethodPost {
		http.Error(w, "Method not allowed", http.StatusMethodNotAllowed)
		return
	}

	var req DeployRequest
	if err := json.NewDecoder(r.Body).Decode(&req); err != nil {
		http.Error(w, err.Error(), http.StatusBadRequest)
		return
	}

	ctx := context.Background()
	cli, err := client.NewClientWithOpts(client.FromEnv, client.WithAPIVersionNegotiation())
	if err != nil {
		http.Error(w, err.Error(), http.StatusInternalServerError)
		return
	}
	defer cli.Close()

	imageName := fmt.Sprintf("%s:%s", DockerHubRepo, req.Tag)
	if err := DeployContainer(ctx, cli, imageName); err != nil {
		http.Error(w, err.Error(), http.StatusInternalServerError)
		return
	}

	w.WriteHeader(http.StatusOK)
	json.NewEncoder(w).Encode(map[string]string{"status": "ok"})
}
