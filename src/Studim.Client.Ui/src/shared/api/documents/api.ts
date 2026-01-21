import { queryOptions } from "@tanstack/react-query";
import { apiClient } from "../client";
import { PaginatedResponse, PaginationParams } from "../types";
import {
  DocumentListItem,
  DocumentDetailsListItem,
  DocumentResponse,
  DocumentFileResponse,
  CreateDocumentRequest,
  CreateDocumentDetailedRequest,
  DocumentFileUploadRequest,
  DocumentStateUpdateRequest,
  DocumentStateUpdateResponse,
  DocumentStateNextResponse,
  DocumentStateHistoryResponse,
} from "./types";

const DOCUMENTS_ENDPOINT = "/documents";

export interface GetDocumentsParams extends PaginationParams {
  filter?: string;
  searchTerm?: string;
}

export const documentsApi = {
  baseKey: "documents",

  /**
   * GET /documents - Get all documents with pagination (Curator only)
   */
  getAll: async (
    params?: GetDocumentsParams
  ): Promise<PaginatedResponse<DocumentListItem>> => {
    return apiClient.get<PaginatedResponse<DocumentListItem>>(
      DOCUMENTS_ENDPOINT,
      {
        params: {
          page: params?.page,
          limit: params?.limit,
          orderBy: params?.orderBy,
          filter: params?.filter,
          searchTerm: params?.searchTerm,
        },
      }
    );
  },

  /**
   * POST /documents - Create document for student with custom state (Curator only)
   */
  create: (data: CreateDocumentDetailedRequest) => {
    const formData = new FormData();
    formData.append("studentId", data.studentId.toString());
    formData.append("typeId", data.typeId.toString());
    formData.append("state", data.state.toString());
    data.files.forEach((file) => formData.append("files", file));

    return apiClient.postForm<DocumentResponse>(DOCUMENTS_ENDPOINT, formData);
  },

  /**
   * GET /documents/me - Get all documents for authenticated user
   */
  getAllMeDocuments: async (): Promise<DocumentDetailsListItem[]> => {
    return apiClient.get<DocumentDetailsListItem[]>(
      `${DOCUMENTS_ENDPOINT}/me`
    );
  },

  /**
   * POST /documents/me - Create or update document for authenticated user
   */
  createMeDocument: (data: CreateDocumentRequest) => {
    const formData = new FormData();
    formData.append("typeId", data.typeId.toString());
    data.files.forEach((file) => formData.append("files", file));

    return apiClient.postForm<DocumentResponse>(
      `${DOCUMENTS_ENDPOINT}/me`,
      formData
    );
  },

  /**
   * GET /documents/{documentId}/files - Get all files for a document
   */
  getFiles: async (documentId: number) => {
    return apiClient.get<DocumentFileResponse[]>(
      `${DOCUMENTS_ENDPOINT}/${documentId}/files`
    );
  },

  /**
   * POST /documents/{documentId}/files - Upload files to document (Curator only)
   */
  uploadFiles: (documentId: number, files: File[]) => {
    const formData = new FormData();
    files.forEach((file) => formData.append("files", file));

    return apiClient.postForm<DocumentResponse>(
      `${DOCUMENTS_ENDPOINT}/${documentId}/files`,
      formData
    );
  },

  /**
   * DELETE /documents/{documentId}/files/{fileId} - Delete file from document (Curator only)
   */
  deleteFile: (documentId: number, fileId: number) => {
    return apiClient.delete(
      `${DOCUMENTS_ENDPOINT}/${documentId}/files/${fileId}`
    );
  },

  /**
   * GET /documents/{documentId}/states/next - Get available next states
   */
  getNextStates: async (documentId: number) => {
    return apiClient.get<DocumentStateNextResponse>(
      `${DOCUMENTS_ENDPOINT}/${documentId}/states/next`
    );
  },

  getNextStatesQueryOptions: (documentId: number) => {
    return queryOptions({
      queryKey: [documentsApi.baseKey, "states", "next", documentId] as const,
      queryFn: ({ signal }) =>
        apiClient.get<DocumentStateNextResponse>(
          `${DOCUMENTS_ENDPOINT}/${documentId}/states/next`,
          { signal }
        ),
      enabled: documentId > 0,
    });
  },

  /**
   * PATCH /documents/{documentId}/states - Update document state (Curator only)
   */
  updateState: (documentId: number, data: DocumentStateUpdateRequest) => {
    return apiClient.patch<DocumentStateUpdateResponse>(
      `${DOCUMENTS_ENDPOINT}/${documentId}/states`,
      data
    );
  },

  /**
   * GET /documents/{documentId}/states/history - Get state change history
   */
  getStateHistory: async (documentId: number) => {
    return apiClient.get<DocumentStateHistoryResponse>(
      `${DOCUMENTS_ENDPOINT}/${documentId}/states/history`
    );
  },

  /*  
   * React Query options for getting state change history
   */
  getStateHistoryQueryOptions: (documentId: number) => {
    return queryOptions({
      queryKey: [
        documentsApi.baseKey,
        "states",
        "history",
        documentId,
      ] as const,
      queryFn: ({ signal }) =>
        apiClient.get<DocumentStateHistoryResponse>(
          `${DOCUMENTS_ENDPOINT}/${documentId}/states/history`,
          { signal }
        ),
      enabled: documentId > 0,
    });
  },
};
