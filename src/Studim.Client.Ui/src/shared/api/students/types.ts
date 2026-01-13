// Student-related types matching the backend DTOs

export interface StudentResponse {
  id: number;
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  phoneNumber: string;
  status: number;
  user: {
    id: number;
    email: string;
    role: number;
  };
  curator: {
    id: number;
    firstName: string;
    lastName: string;
  } | null;
}

export interface CreateStudentProfileRequest {
  firstName: string;
  lastName: string;
  dateOfBirth: string;
  phoneNumber: string;
}

export interface CreateStudentProfileResponse {
  id: number;
  dateOfBirth: string;
  phoneNumber: string;
  curatorId: number;
  firstName: string;
  lastName: string;
}

export interface UpdateStudentRequest {
  firstName: string;
  lastName: string;
}

// Student status types
export enum StudentStatus {
  Application = 0,
  Enrollment = 1,
  Relocation = 2,
  Legalization = 3,
  Archive = 4,
}

export interface AvailableStatusesResponse {
  statuses: StudentStatus[];
}

export interface UpdateStudentStatusRequest {
  status: StudentStatus;
  comment?: string;
}

export interface UpdateStudentStatusResponse {
  studentId: number;
  previousStatus: StudentStatus;
  currentStatus: StudentStatus;
  allowedNextStatuses: StudentStatus[];
}

// Student document types
export interface StudentDocumentBlob {
  id: number;
  fileName: string;
  contentType: string;
  sizeInBytes: number;
  blobUri: string;
  uploadedAt: string;
}

export enum StudentDocumentState {
  NotUploaded = 0,
  Uploaded = 1,
  InReview = 2,
  Approved = 3,
  Rejected = 4,
}

export interface StudentDocument {
  id: number;
  requirementId: number;
  documentTypeName: string;
  documentTypeCode: string;
  state: StudentDocumentState;
  isMandatory: boolean;
  isRequiredPhysicalCopy: boolean;
  deadlineAt: string | null;
  blobs: StudentDocumentBlob[];
  createdAt: string;
  updatedAt: string;
}

export interface StudentDocumentsResponse {
  documents: StudentDocument[];
}

// Helper to get full student name
export function getStudentFullName(student: StudentResponse): string {
  const parts = [student.firstName, student.lastName].filter(Boolean);
  return parts.length > 0 ? parts.join(" ") : "Невідомий студент";
}

// Address types
export enum AddressType {
  Slovak = 1,
  Ukrainian = 2,
  Other = 3,
}

export interface AddressResponse {
  id: number;
  type: AddressType;
  street: string;
  city: string;
  state: string;
  zipCode: string;
  country: string;
}

export interface CreateAddressRequest {
  type: AddressType;
  street: string;
  city: string;
  state: string;
  zipCode: string;
  country: string;
}

// Helper to get student status label
export function getStudentStatusLabel(status: StudentStatus): string {
  const labels: Record<StudentStatus, string> = {
    [StudentStatus.Application]: "Заява",
    [StudentStatus.Enrollment]: "Зарахування",
    [StudentStatus.Relocation]: "Переїзд",
    [StudentStatus.Legalization]: "Легалізація",
    [StudentStatus.Archive]: "Архів",
  };
  return labels[status] || "Невідомо";
}

// Helper to get document state label
export function getDocumentStateLabel(state: StudentDocumentState): string {
  const labels: Record<StudentDocumentState, string> = {
    [StudentDocumentState.NotUploaded]: "Не завантажено",
    [StudentDocumentState.Uploaded]: "Завантажено",
    [StudentDocumentState.InReview]: "На перевірці",
    [StudentDocumentState.Approved]: "Підтверджено",
    [StudentDocumentState.Rejected]: "Відхилено",
  };
  return labels[state] || "Невідомо";
}
