import { queryOptions } from "@tanstack/react-query";
import { apiClient } from "../client";
import { PaginatedResponse, PaginationParams } from "../types";
import {
  DocumentResponse,
  DocumentTypeMeResponse,
  DocumentUploadResponse,
  DocumentTypeDetailResponse,
  AvailableDocumentStatesResponse,
  UpdateDocumentStateRequest,
  UpdateDocumentStateResponse,
} from "./types";

const DOCUMENTS_ENDPOINT = "/documents";

export interface GetDocumentsParams extends PaginationParams {
  // Additional document-specific filters can be added here
}

export const documentsApi = {
  baseKey: "documents",

  getAll: async (
    params?: GetDocumentsParams
  ): Promise<PaginatedResponse<DocumentResponse>> => {
    return apiClient.get<PaginatedResponse<DocumentResponse>>(
      DOCUMENTS_ENDPOINT,
      {
        params: {
          page: params?.page,
          limit: params?.limit,
          orderBy: params?.orderBy,
          filter: params?.filter,
          searchTerm: params?.search,
        },
      }
    );
  },

  getMyDocumentTypesQueryOptions: () => {
    return queryOptions({
      queryKey: [documentsApi.baseKey, "types", "me"] as const,
      queryFn: ({ signal }) =>
        apiClient.get<DocumentTypeMeResponse[]>(
          `${DOCUMENTS_ENDPOINT}/types/me`,
          { signal }
        ),
    });
  },

  updateMyDocumentTypes: (typeId: number, files: File[]) => {
    const formData = new FormData();
    files.forEach((file) => formData.append("files", file));

    return apiClient.putForm<DocumentUploadResponse>(
      `${DOCUMENTS_ENDPOINT}/types/${typeId}/me`,
      formData
    );
  },

  getById: async (id: number): Promise<DocumentResponse> => {
    return apiClient.get<DocumentResponse>(`${DOCUMENTS_ENDPOINT}/${id}`);
  },

  getTypeById: async (typeId: number): Promise<DocumentTypeDetailResponse> => {
    return apiClient.get<DocumentTypeDetailResponse>(
      `${DOCUMENTS_ENDPOINT}/types/${typeId}`
    );
  },

  getAvailableStatesQueryOptions: (documentId: number) => {
    return queryOptions({
      queryKey: [documentsApi.baseKey, "states", documentId] as const,
      queryFn: ({ signal }) =>
        apiClient.get<AvailableDocumentStatesResponse>(
          `${DOCUMENTS_ENDPOINT}/${documentId}/states/next`,
          { signal }
        ),
      enabled: documentId > 0,
    });
  },

  updateDocumentState: (
    documentId: number,
    data: UpdateDocumentStateRequest
  ) => {
    return apiClient.patch<UpdateDocumentStateResponse>(
      `${DOCUMENTS_ENDPOINT}/${documentId}/states`,
      data
    );
  },
};
