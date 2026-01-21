
import { documentsApi, GetDocumentsParams } from "./api";
import { PaginatedResponse } from "../types";
import {
  useMutation,
  useQuery,
  useQueryClient,
  UseQueryOptions,
} from "@tanstack/react-query";
import {
  DocumentDetailsListItem,
  DocumentListItem,
  DocumentResponse,
  DocumentFileResponse,
  CreateDocumentRequest,
  CreateDocumentDetailedRequest,
  DocumentStateUpdateRequest,
  DocumentStateNextResponse,
  DocumentStateHistoryResponse,
} from "./types";

/**
 * Get all documents with pagination (Curator only)
 */
export function useDocuments(
  params?: GetDocumentsParams,
  options?: Omit<
    UseQueryOptions<PaginatedResponse<DocumentListItem>>,
    "queryKey" | "queryFn"
  >
) {
  return useQuery({
    queryKey: [documentsApi.baseKey, "list", params] as const,
    queryFn: () => documentsApi.getAll(params),
    ...options,
  });
}

/**
 * Create document for student with custom state (Curator only)
 */
export function useCreateDocument() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (data: CreateDocumentDetailedRequest) =>
      documentsApi.create(data),
    async onSuccess() {
      await queryClient.invalidateQueries({
        queryKey: [documentsApi.baseKey],
      });
    },
  });
}

/**
 * Get all documents for authenticated user
 */
export function useDocumentsMe(
  options?: Omit<
    UseQueryOptions<DocumentDetailsListItem[]>,
    "queryKey" | "queryFn"
  >
) {
  return useQuery({
    queryKey: [documentsApi.baseKey, "me"] as const,
    queryFn: () => documentsApi.getAllMeDocuments(),
    ...options,
  });
}

/**
 * Create or update document for authenticated user
 */
export function useCreateMeDocument() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (data: CreateDocumentRequest) =>
      documentsApi.createMeDocument(data),
    async onSuccess() {
      await queryClient.invalidateQueries({
        queryKey: [documentsApi.baseKey, "me"],
      });
    },
  });
}

/**
 * Get all files for a document
 */
export function useDocumentFiles(
  documentId: number,
  options?: Omit<UseQueryOptions<DocumentFileResponse[]>, "queryKey" | "queryFn">
) {
  return useQuery({
    queryKey: [documentsApi.baseKey, "files", documentId] as const,
    queryFn: () => documentsApi.getFiles(documentId),
    enabled: documentId > 0,
    ...options,
  });
}

/**
 * Upload files to document (Curator only)
 */
export function useUploadFiles() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ documentId, files }: { documentId: number; files: File[] }) =>
      documentsApi.uploadFiles(documentId, files),
    async onSuccess(_, variables) {
      await queryClient.invalidateQueries({
        queryKey: [documentsApi.baseKey, "files", variables.documentId],
      });
      await queryClient.invalidateQueries({
        queryKey: [documentsApi.baseKey],
      });
    },
  });
}

/**
 * Delete file from document (Curator only)
 */
export function useDeleteFile() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ documentId, fileId }: { documentId: number; fileId: number }) =>
      documentsApi.deleteFile(documentId, fileId),
    async onSuccess(_, variables) {
      await queryClient.invalidateQueries({
        queryKey: [documentsApi.baseKey, "files", variables.documentId],
      });
      await queryClient.invalidateQueries({
        queryKey: [documentsApi.baseKey],
      });
    },
  });
}

/**
 * Get available next states
 */
export function useNextStates(documentId: number) {
  return useQuery({
    ...documentsApi.getNextStatesQueryOptions(documentId),
  });
}

/**
 * Update document state (Curator only)
 */
export function useUpdateDocumentState() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      documentId,
      data,
    }: {
      documentId: number;
      data: DocumentStateUpdateRequest;
    }) => documentsApi.updateState(documentId, data),
    async onSuccess(_, variables) {
      await queryClient.invalidateQueries({
        queryKey: [documentsApi.baseKey],
      });
      await queryClient.invalidateQueries({
        queryKey: [documentsApi.baseKey, "states", "history", variables.documentId],
      });
    },
  });
}

/**
 * Get state change history
 */
export function useStateHistory(documentId: number) {
  return useQuery({
    ...documentsApi.getStateHistoryQueryOptions(documentId),
  });
}
