import { apiClient } from "../client";
import { CreateAdminProfileRequest, CreateAdminProfileResponse } from "./types";

const CURATORS_ENDPOINT = "/curators";

export const adminsApi = {
  baseKey: "admins",

  createAdminProfile: (data: CreateAdminProfileRequest) => {
    return apiClient.post<CreateAdminProfileResponse>(
      `${CURATORS_ENDPOINT}/me`,
      data
    );
  },
};
