import { DocumentTypeResponse } from "../documentTypes";
import { StudentResponse } from "../students";

export enum DocumentState {
  Uploaded = 1,
  Sent,
  Received,
  Approved,
  Rejected
}

export const DocumentStateLabels: Record<DocumentState, string> = {
  [DocumentState.Uploaded]: "Завантажено",
  [DocumentState.Sent]: "Надіслано",
  [DocumentState.Received]: "Отримано",
  [DocumentState.Approved]: "Прийнято",
  [DocumentState.Rejected]: "Відхилено",
};

export interface DocumentFileResponse {
  id: number;
  fileName: string;
  contentType: string;
  sizeInBytes: number;
  downloadUrl: string;
}

export interface DocumentFileUploadRequest {
  files: File[];
}

export interface CreateDocumentDetailedRequest {
  studentId: number;
  typeId: number;
  state: DocumentState;
  files: File[];
}

export interface CreateDocumentRequest {
  typeId: number;
  files: File[];
}

export interface DocumentDetailsListItem {
  id: number;
  type: DocumentTypeResponse;
  state: DocumentState;
  createdAt: string;
  updatedAt: string | null;
  stateChangedAt: string | null;
  files: DocumentFileResponse[];
}

export interface DocumentListItem {
  id: number;
  student: StudentResponse;
  type: DocumentTypeResponse;
  state: DocumentState;
  fileCount: number;
  createdAt: string;
  updatedAt: string | null;
  stateChangedAt: string | null;
}

export interface DocumentResponse {
  id: number;
  studentId: number;
  typeId: number;
  state: DocumentState;
  createdAt: string;
  updatedAt: string | null;
  files: DocumentFileResponse[];
}



























// ==================== DocumentState ====================

export interface DocumentStateUpdateRequest {
  state: DocumentState;
}

export interface DocumentStateUpdateResponse {
  id: number;
  state: DocumentState;
  updatedAt: string | null;
}

export interface DocumentStateNextResponse {
  states: DocumentState[];
}

export interface DocumentStateHistoryItem {
  id: number;
  fromStatus: DocumentState;
  toStatus: DocumentState;
  createdAt: string;
}

export interface DocumentStateHistoryResponse {
  history: DocumentStateHistoryItem[];
}

// ==================== Helper Functions ====================

export function getDocumentStateLabel(state: DocumentState): string {
  return DocumentStateLabels[state] ?? "Невідомо";
}
