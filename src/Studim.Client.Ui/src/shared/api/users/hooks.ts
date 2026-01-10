import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { usersApi } from "./api";
import { LogoutResponse } from "./types";

export function useCurrentUser() {
  return useQuery({
    ...usersApi.getMeQueryOptions(),
  });
}

export function useLogout() {
  const queryClient = useQueryClient();

  return useMutation<LogoutResponse, Error, void>({
    mutationFn: () => usersApi.logout(),
    onSuccess: () => {
      queryClient.invalidateQueries({ queryKey: [usersApi.baseKey, "me"] });
      window.location.href = "/";
    },
  });
}
