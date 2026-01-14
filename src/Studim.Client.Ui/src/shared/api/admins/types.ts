// Admin-related types matching the backend DTOs

export interface CreateAdminProfileRequest {
  firstName: string;
  lastName: string;
}

export interface CreateAdminProfileResponse {
  id: number;
  firstName: string;
  lastName: string;
}
