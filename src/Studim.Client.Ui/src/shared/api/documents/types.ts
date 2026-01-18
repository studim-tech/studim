// Document-related types matching the backend DTOs

export enum DocumentState {
  Pending = 0,
  Uploaded = 1,
  Sent = 2,
  Received = 3,
  Approved = 4,
  Rejected = 5,
}

export const DocumentStateLabels: Record<DocumentState, string> = {
  [DocumentState.Pending]: "Очікує",
  [DocumentState.Uploaded]: "Завантажено",
  [DocumentState.Sent]: "Надіслано",
  [DocumentState.Received]: "Отримано",
  [DocumentState.Approved]: "Прийнято",
  [DocumentState.Rejected]: "Відхилено",
};

export type DocumentStage =
  | "application"
  | "enrollment"
  | "relocation"
  | "legalization"
  | "archive"
  | string;

export interface DocumentFileResponse {
  id: number;
  documentId: number;
  fileName: string;
  contentType: string;
  sizeInBytes: number;
  blobUri: string;
  createdAt: string;
}

export interface DocumentStudentSummary {
  id: number;
  dateOfBirth: string;
  phoneNumber: string;
  curatorId: number | null;
  firstName: string;
  lastName: string;
}

export interface DocumentTypeSummary {
  id: number;
  name: string;
  code: string;
  stage: DocumentStage;
  description: string;
  deadlineAt: string | null;
  createdAt: string;
  updatedAt: string | null;
}

export interface DocumentResponse {
  id: number;
  student: DocumentStudentSummary;
  type: DocumentTypeSummary;
  state: DocumentState;
  createdAt: string;
  updatedAt: string | null;
  stateChangedAt: string | null;
  files?: DocumentFileResponse[];
}

export interface DocumentUploadResponse {
  id: number;
  studentId: number;
  typeId: number;
  state: DocumentState;
  createdAt: string;
  updatedAt: string | null;
  files: DocumentFileResponse[];
}

// Document structure inside DocumentTypeMeResponse (parent portal)
export interface MyDocumentResponse {
  id: number;
  studentId: number;
  typeId: number;
  state: DocumentState;
  createdAt: string;
  updatedAt: string | null;
  files: DocumentFileResponse[];
}

export interface DocumentTypeMeResponse {
  id: number;
  name: string;
  code: string;
  stage: DocumentStage;
  description: string;
  deadlineAt: string | null;
  document: MyDocumentResponse | null;
}

// Response for /documents/types/{typeId} endpoint
export interface DocumentTypeDetailResponse {
  id: number;
  name: string;
  code: string;
  stage: DocumentStage;
  description: string;
  deadlineAt: string | null;
  createdAt: string;
  updatedAt: string | null;
}

// Response for /documents/{documentId}/states/next
export interface AvailableDocumentStatesResponse {
  states: DocumentState[];
}

// Request for PATCH /documents/{documentId}/states
export interface UpdateDocumentStateRequest {
  state: DocumentState;
}

// Response for PATCH /documents/{documentId}/states
export interface UpdateDocumentStateResponse {
  id: number;
  state: DocumentState;
  updatedAt: string;
}

// Helper function to get document state label
export function getDocumentStateLabel(state: DocumentState): string {
  return DocumentStateLabels[state] ?? "Невідомо";
}
