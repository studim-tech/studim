// Document Type Enum
export enum DocumentType {
  STUDENT_CONFIRMATION = 'student_confirmation',
  CRIMINAL_RECORD = 'criminal_record',
  INSURANCE = 'insurance',
  RESIDENCE_CARD = 'residence_card',
  PASSPORT = 'passport',
  BIRTH_CERTIFICATE = 'birth_certificate',
  EDUCATION_CERTIFICATE = 'education_certificate',
  MEDICAL_CERTIFICATE = 'medical_certificate',
  PHOTO = 'photo',
  OTHER = 'other',
}

// Document Status Enum
export enum DocumentStatus {
  PLANNED = 'planned',
  IN_PROCESS = 'in_process',
  SUBMITTED = 'submitted',
  ACCEPTED = 'accepted',
  REJECTED = 'rejected',
}

// Document Interface
export interface Document {
  id: string;
  studentId: string;
  type: DocumentType;
  status: DocumentStatus;
  issueDate?: Date;
  expiryDate?: Date;
  notes?: string;
  createdAt: Date;
  updatedAt: Date;
}
