import { documentTypesApi, GetDocumentTypesParams } from "./api";
import { DocumentTypeListItem, DocumentTypeResponse } from "./types";
import { PaginatedResponse } from "../types";

import { useQuery, UseQueryOptions } from "@tanstack/react-query";

/*
* Get all document types with optional pagination and filtering
*/
export function useDocumentTypes(
    params?: GetDocumentTypesParams,
    options?: Omit<
        UseQueryOptions<PaginatedResponse<DocumentTypeListItem>, Error>,
        "queryKey" | "queryFn"
    >
) {
    return useQuery<PaginatedResponse<DocumentTypeListItem>, Error>({
        queryKey: ["documentTypes", params] as const,
        queryFn: () => documentTypesApi.getAll(params),
        ...options,
    });
}

/*
* Get document type by ID
*/
export function useDocumentType(
    id: number,
    options?: Omit<
        UseQueryOptions<DocumentTypeResponse, Error>,
        "queryKey" | "queryFn" | "enabled"
    >
) {
    return useQuery<DocumentTypeResponse, Error>({
        queryKey: ["documentTypes", id] as const,
        queryFn: () => documentTypesApi.getById(id),
        enabled: id > 0,
        ...options,
    });
}
