import { queryOptions } from "@tanstack/react-query";
import { apiClient } from "../client";
import { PaginatedResponse, PaginationParams } from "../types";
import {
  StudentResponse,
  UpdateStudentRequest,
  CreateStudentProfileRequest,
  CreateStudentProfileResponse,
  StudentDocumentsResponse,
  AvailableStatusesResponse,
  UpdateStudentStatusRequest,
  UpdateStudentStatusResponse,
  AddressResponse,
  CreateAddressRequest,
} from "./types";

const STUDENTS_ENDPOINT = "/students";

export interface GetStudentsParams extends PaginationParams {
  // Additional student-specific filters can be added here
}

export const studentsApi = {
  baseKey: "students",

  getStudentsQueryOptions: (params?: GetStudentsParams) => {
    return queryOptions({
      queryKey: [studentsApi.baseKey, "list", params] as const,
      queryFn: ({ signal }) =>
        apiClient.get<PaginatedResponse<StudentResponse>>(STUDENTS_ENDPOINT, {
          params: {
            page: params?.page,
            limit: params?.limit,
            orderBy: params?.orderBy,
            filter: params?.filter,
            searchTerm: params?.search,
          },
          signal,
        }),
      // Keep previous data while fetching new results (smooth UX)
      placeholderData: (previousData) => previousData,
    });
  },

  getStudentQueryOptions: (id: number) => {
    return queryOptions({
      queryKey: [studentsApi.baseKey, "detail", id] as const,
      queryFn: ({ signal }) =>
        apiClient.get<StudentResponse>(`${STUDENTS_ENDPOINT}/${id}`, {
          signal,
        }),
      enabled: id > 0,
    });
  },

  getStudentDocumentsQueryOptions: (studentId: number) => {
    return queryOptions({
      queryKey: [studentsApi.baseKey, "documents", studentId] as const,
      queryFn: ({ signal }) =>
        apiClient.get<StudentDocumentsResponse>(
          `${STUDENTS_ENDPOINT}/${studentId}/documents`,
          { signal }
        ),
      enabled: studentId > 0,
    });
  },

  getAvailableStatusesQueryOptions: (studentId: number) => {
    return queryOptions({
      queryKey: [studentsApi.baseKey, "statuses", studentId] as const,
      queryFn: ({ signal }) =>
        apiClient.get<AvailableStatusesResponse>(
          `${STUDENTS_ENDPOINT}/${studentId}/statuses/next`,
          { signal }
        ),
      enabled: studentId > 0,
    });
  },

  updateStudent: (id: number, data: UpdateStudentRequest) => {
    return apiClient.put<StudentResponse>(`${STUDENTS_ENDPOINT}/${id}`, data);
  },

  updateStudentStatus: (id: number, data: UpdateStudentStatusRequest) => {
    return apiClient.patch<UpdateStudentStatusResponse>(
      `${STUDENTS_ENDPOINT}/${id}/statuses`,
      data
    );
  },

  // Address endpoints
  getStudentAddressesQueryOptions: (studentId: number) => {
    return queryOptions({
      queryKey: [studentsApi.baseKey, "addresses", studentId] as const,
      queryFn: ({ signal }) =>
        apiClient.get<AddressResponse[]>(
          `${STUDENTS_ENDPOINT}/${studentId}/addresses`,
          { signal }
        ),
      enabled: studentId > 0,
    });
  },

  createStudentAddress: (studentId: number, data: CreateAddressRequest) => {
    return apiClient.post<AddressResponse>(
      `${STUDENTS_ENDPOINT}/${studentId}/addresses`,
      data
    );
  },

  createStudentProfile: (data: CreateStudentProfileRequest) => {
    return apiClient.post<CreateStudentProfileResponse>(
      `${STUDENTS_ENDPOINT}/me`,
      data
    );
  },
};
