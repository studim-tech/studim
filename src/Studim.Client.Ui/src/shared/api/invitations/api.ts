import { apiClient } from "../client";
import { CreateInvitationRequest, InvitationResponse } from "./types";

const INVITATIONS_ENDPOINT = "/api/invitations";

export const invitationsApi = {
  /**
   * Creates a new invitation (sends email to student)
   */
  create: async (
    data: CreateInvitationRequest
  ): Promise<InvitationResponse> => {
    return apiClient.post<InvitationResponse>(INVITATIONS_ENDPOINT, data);
  },
};
