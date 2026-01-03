import { apiClient } from "../client";
import { PaginatedResponse, PaginationParams } from "../types";
import { StudentResponse } from "./types";

const STUDENTS_ENDPOINT = "/students";

export interface GetStudentsParams extends PaginationParams {
  // Additional student-specific filters can be added here
}

export const studentsApi = {
  /**
   * Fetches all students with pagination and filtering
   */
  getAll: async (
    params?: GetStudentsParams
  ): Promise<PaginatedResponse<StudentResponse>> => {
    return apiClient.get<PaginatedResponse<StudentResponse>>(
      STUDENTS_ENDPOINT,
      {
        params: {
          page: params?.page,
          limit: params?.limit,
          orderBy: params?.orderBy,
          filter: params?.filter,
        },
      }
    );
  },

  /**
   * Fetches a single student by ID
   */
  getById: async (id: number): Promise<StudentResponse> => {
    return apiClient.get<StudentResponse>(`${STUDENTS_ENDPOINT}/${id}`);
  },
};
