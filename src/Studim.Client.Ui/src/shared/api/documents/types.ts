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
