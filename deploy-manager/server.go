package main

import (
	"encoding/json"
	"fmt"
	"log"
	"net/http"
)

type DeployRequest struct {
	Service string `json:"service"`
	Tag     string `json:"tag"`
}

type ServiceStatus struct {
	Name    string `json:"name"`
	Version string `json:"version"`
	Status  string `json:"status"`
}

type TagInfo struct {
	Name    string `json:"name"`
	Updated string `json:"updated"`
}

func startWebServer(port string) {
	http.HandleFunc("/", func(w http.ResponseWriter, r *http.Request) {
		http.ServeFile(w, r, "web/index.html")
	})

	http.HandleFunc("/api/services", handleGetServices)
	http.HandleFunc("/api/status", handleGetStatus)
	http.HandleFunc("/api/tags", handleGetTags)
	http.HandleFunc("/api/deploy", handleDeploy)

	addr := ":" + port
	fmt.Printf("🌐 Web UI available at http://localhost%s\n", addr)
	log.Fatal(http.ListenAndServe(addr, nil))
}

func handleGetServices(w http.ResponseWriter, r *http.Request) {
	w.Header().Set("Content-Type", "application/json")

	serviceList := make([]map[string]string, len(Services))
	for i, svc := range Services {
		serviceList[i] = map[string]string{
			"name": svc.Name,
			"repo": svc.DockerRepo,
		}
	}

	json.NewEncoder(w).Encode(serviceList)
}

func handleGetStatus(w http.ResponseWriter, r *http.Request) {
	w.Header().Set("Content-Type", "application/json")

	versions, err := GetCurrentVersions()
	if err != nil {
		http.Error(w, err.Error(), http.StatusInternalServerError)
		return
	}

	statuses := make([]ServiceStatus, len(Services))
	for i, svc := range Services {
		status, _ := GetServiceStatus(svc.Name)
		statuses[i] = ServiceStatus{
			Name:    svc.Name,
			Version: versions[svc.Name],
			Status:  status,
		}
	}

	json.NewEncoder(w).Encode(statuses)
}

func handleGetTags(w http.ResponseWriter, r *http.Request) {
	w.Header().Set("Content-Type", "application/json")

	serviceName := r.URL.Query().Get("service")
	if serviceName == "" {
		http.Error(w, "service parameter required", http.StatusBadRequest)
		return
	}

	tags, err := FetchDockerHubTags(serviceName)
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

	if req.Service == "" || req.Tag == "" {
		http.Error(w, "service and tag are required", http.StatusBadRequest)
		return
	}

	if err := DeployService(req.Service, req.Tag); err != nil {
		http.Error(w, err.Error(), http.StatusInternalServerError)
		return
	}

	w.WriteHeader(http.StatusOK)
	json.NewEncoder(w).Encode(map[string]string{"status": "ok"})
}
