import {
  useMutation,
  useQuery,
  useQueryClient,
  UseQueryOptions,
} from "@tanstack/react-query";
import { documentsApi, GetDocumentsParams } from "./api";
import { DocumentResponse } from "./types";
import { PaginatedResponse } from "../types";

export const documentKeys = {
  all: ["documents"] as const,
  lists: () => [...documentKeys.all, "list"] as const,
  list: (params?: GetDocumentsParams) =>
    [...documentKeys.lists(), params] as const,
  details: () => [...documentKeys.all, "detail"] as const,
  detail: (id: number) => [...documentKeys.details(), id] as const,
};

export function useDocuments(
  params?: GetDocumentsParams,
  options?: Omit<
    UseQueryOptions<PaginatedResponse<DocumentResponse>>,
    "queryKey" | "queryFn"
  >
) {
  return useQuery({
    queryKey: documentKeys.list(params),
    queryFn: () => documentsApi.getAll(params),
    ...options,
  });
}

export function useDocument(
  id: number,
  options?: Omit<UseQueryOptions<DocumentResponse>, "queryKey" | "queryFn">
) {
  return useQuery({
    queryKey: documentKeys.detail(id),
    queryFn: () => documentsApi.getById(id),
    enabled: id > 0,
    ...options,
  });
}

export function useMyDocumentTypes() {
  return useQuery({
    ...documentsApi.getMyDocumentTypesQueryOptions(),
  });
}

export function useUpdateMyDocumentTypeFiles() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ typeId, files }: { typeId: number; files: File[] }) =>
      documentsApi.updateMyDocumentTypes(typeId, files),

    async onSettled() {
      await queryClient.invalidateQueries({
        queryKey: [documentsApi.baseKey, "types", "me"],
      });
    },
  });
}
