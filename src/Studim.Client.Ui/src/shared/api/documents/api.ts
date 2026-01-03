import { apiClient } from "../client";
import { PaginatedResponse, PaginationParams } from "../types";
import { DocumentResponse } from "./types";

const DOCUMENTS_ENDPOINT = "/documents";

export interface GetDocumentsParams extends PaginationParams {
  // Additional document-specific filters can be added here
}

export const documentsApi = {
  /**
   * Fetches all documents with pagination and filtering
   */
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
        },
      }
    );
  },

  /**
   * Fetches a single document by ID
   */
  getById: async (id: number): Promise<DocumentResponse> => {
    return apiClient.get<DocumentResponse>(`${DOCUMENTS_ENDPOINT}/${id}`);
  },
};
