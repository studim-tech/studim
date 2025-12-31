import { useState, useEffect, useCallback } from "react";
import { checkHealth, HealthCheckResponse } from "../shared/api/api";

interface UseHealthCheckResult {
  isHealthy: boolean | null;
  isLoading: boolean;
  error: string | null;
  data: HealthCheckResponse | null;
  refetch: () => void;
}

export function useHealthCheck(): UseHealthCheckResult {
  const [isHealthy, setIsHealthy] = useState<boolean | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [data, setData] = useState<HealthCheckResponse | null>(null);

  const fetchHealth = useCallback(async () => {
    setIsLoading(true);
    setError(null);

    try {
      const response = await checkHealth();
      setData(response);
      setIsHealthy(response.status === "Healthy");
    } catch (err) {
      setError(err instanceof Error ? err.message : "Health check failed");
      setIsHealthy(false);
      setData(null);
    } finally {
      setIsLoading(false);
    }
  }, []);

  useEffect(() => {
    fetchHealth();
  }, [fetchHealth]);

  return {
    isHealthy,
    isLoading,
    error,
    data,
    refetch: fetchHealth,
  };
}
