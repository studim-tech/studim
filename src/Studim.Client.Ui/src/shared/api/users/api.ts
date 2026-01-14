import { queryOptions } from "@tanstack/react-query";
import { apiClient } from "../client";
import { UserResponse, LogoutResponse } from "./types";

const USERS_ENDPOINT = "/users";
const AUTH_ENDPOINT = "/auth";

export const usersApi = {
  baseKey: "users",

  getMeQueryOptions: () => {
    return queryOptions({
      queryKey: [usersApi.baseKey, "me"] as const,
      queryFn: ({ signal }) =>
        apiClient.get<UserResponse>(`${USERS_ENDPOINT}/me`, { signal }),
      staleTime: 5 * 60 * 1000, // 5 minutes
      retry: false, // Don't retry on 401 (user not logged in)
    });
  },

  logout: async (): Promise<LogoutResponse> => {
    return apiClient.post<LogoutResponse>(`${AUTH_ENDPOINT}/logout`);
  },
};
