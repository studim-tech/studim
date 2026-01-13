import { useMutation, useQueryClient } from "@tanstack/react-query";
import { adminsApi } from "./api";
import { CreateAdminProfileRequest } from "./types";

export function useCreateAdminProfile() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (data: CreateAdminProfileRequest) =>
      adminsApi.createAdminProfile(data),
    async onSettled() {
      // Invalidate current user to refresh admin data
      await queryClient.invalidateQueries({
        queryKey: ["currentUser"],
      });
      await queryClient.invalidateQueries({
        queryKey: [adminsApi.baseKey],
      });
    },
  });
}
