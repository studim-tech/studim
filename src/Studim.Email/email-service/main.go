package main

import (
	"log"

	"email-service/internal/app"
)

func main() {
	application := app.New()

	if err := application.Run(); err != nil {
		log.Fatalf("Application error: %v", err)
	}
}
