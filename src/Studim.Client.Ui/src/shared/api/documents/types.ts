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

export interface DocumentBlobSummary {
  id: number;
  fileName: string;
  contentType: string;
  sizeInBytes: number;
  uploadedAt: string;
}

export interface DocumentResponse {
  id: number;
  studentId: number;
  studentFirstName: string | null;
  studentLastName: string | null;
  requirementId: number;
  state: DocumentState;
  isMandatory: boolean;
  isRequiredPhysicalCopy: boolean;
  blobCount: number;
  blobs: DocumentBlobSummary[];
  createdAt: string;
  updatedAt: string | null;
  stateChangedAt: string | null;
}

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

export interface DocumentResponse {
  id: number;
  studentId: number;
  typeId: number;
  state: DocumentState;
  createdAt: string;
  updatedAt: string | null;
  files: DocumentFileResponse[];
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

export interface DocumentTypeMeResponse {
  id: number;
  name: string;
  code: string;
  stage: DocumentStage;
  description: string;
  deadlineAt: string | null;
  document: DocumentResponse | null;
}
