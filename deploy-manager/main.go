package main

import (
	"fmt"
	"log"
)

func main() {
	// Authenticate with Docker Hub
	if err := AuthenticateDockerHub(); err != nil {
		log.Fatalf("Authentication failed: %v", err)
	}

	fmt.Println("✅ Authenticated with Docker Hub")
	startWebServer("3001")
}
