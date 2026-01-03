// Invitation-related types matching the backend DTOs

export interface CreateInvitationRequest {
  email: string;
}

export interface InvitationResponse {
  id: number;
  email: string;
  token: string;
  expiresAt: string;
}
