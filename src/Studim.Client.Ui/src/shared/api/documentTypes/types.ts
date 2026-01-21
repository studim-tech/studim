export interface DocumentTypeCreateRequest {
    name: string;
    code: string;
    stage: string;
    description?: string;
    deadlineAt?: string | null;
}

export interface DocumentTypeUpdateRequest {
    name?: string;
    code?: string;
    stage?: string;
    description?: string;
    deadlineAt?: string | null;
}

export interface DocumentTypeResponse {
    id: number;
    name: string;
    code: string;
    stage: string;
    description: string;
    deadlineAt: string | null;
    createdAt: string;
    updatedAt: string | null;
}

export interface DocumentTypeListItem {
    id: number;
    name: string;
    code: string;
    stage: string;
    description: string;
    deadlineAt: string | null;
}