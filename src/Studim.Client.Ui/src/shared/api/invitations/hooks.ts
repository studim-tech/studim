import { useMutation, useQueryClient } from "@tanstack/react-query";
import { invitationsApi } from "./api";
import { CreateInvitationRequest, InvitationResponse } from "./types";
import { studentsApi } from "../students/api";

export function useCreateInvitation() {
  const queryClient = useQueryClient();

  return useMutation<InvitationResponse, Error, CreateInvitationRequest>({
    mutationFn: (data) => invitationsApi.create(data),
    onSuccess: () => {
      // Invalidate students list to refresh after new invitation
      queryClient.invalidateQueries({ queryKey: [studentsApi.baseKey] });
    },
  });
}
