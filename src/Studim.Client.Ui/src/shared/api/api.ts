// API configuration and utilities

const API_BASE_URL = import.meta.env.VITE_API_URL || "http://localhost:5066";

export interface HealthCheckResponse {
  status: string;
  timestamp: string;
  service: string;
}

export async function checkHealth(): Promise<HealthCheckResponse> {
  const response = await fetch(`${API_BASE_URL}/health`, {
    credentials: "include",
  });
  if (!response.ok) {
    throw new Error(`Health check failed: ${response.status}`);
  }
  return response.json();
}

export { API_BASE_URL };
