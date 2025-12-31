FROM golang:1.24-alpine AS builder
WORKDIR /app
COPY go.mod go.sum ./
RUN go mod download
COPY *.go ./
COPY web ./web
RUN go build -o deploy-manager

FROM alpine:latest
RUN apk --no-cache add ca-certificates docker-cli docker-cli-compose
WORKDIR /app
COPY --from=builder /app/deploy-manager .
COPY web ./web
EXPOSE 3001
CMD ["./deploy-manager"]
