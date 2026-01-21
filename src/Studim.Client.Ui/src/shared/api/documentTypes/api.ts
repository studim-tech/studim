import {PaginatedResponse, PaginationParams} from "../types";
import {DocumentTypeCreateRequest, DocumentTypeListItem, DocumentTypeResponse} from "./types";
import {apiClient} from "../client";


const DOCUMENT_TYPES_ENDPOINT = "/document-types";

export interface GetDocumentTypesParams extends PaginationParams {}

export const documentTypesApi = {
    baseKey: "document-types",
    
    /*    
     * Get all document types with optional pagination and filtering
     */
    getAll: async (
        params?:GetDocumentTypesParams
    ): Promise<PaginatedResponse<DocumentTypeListItem>> => {
        return apiClient.get<PaginatedResponse<DocumentTypeListItem>>(
            DOCUMENT_TYPES_ENDPOINT,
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
    
    /*
     * Get document type by ID
     */
    getById: async (
        typeId: number
    ): Promise<DocumentTypeResponse> => {
        return apiClient.get<DocumentTypeResponse>(
            `${DOCUMENT_TYPES_ENDPOINT}/${typeId}`
        );
    },
    
    /*
     * Create a new document type
     */
    create: async (
        data: DocumentTypeCreateRequest
    ): Promise<DocumentTypeResponse> => {
        return apiClient.post<DocumentTypeResponse>(
            DOCUMENT_TYPES_ENDPOINT,
            data
        );
    },
    
    
    /* 
     * Update an existing document type
     */
    update: async (
        typeId: number,
        data: Partial<DocumentTypeCreateRequest>
    ): Promise<DocumentTypeResponse> => {
        return apiClient.put<DocumentTypeResponse>(
            `${DOCUMENT_TYPES_ENDPOINT}/${typeId}`,
            data
        );
    },
}