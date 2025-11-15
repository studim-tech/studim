import { DocumentType } from '../types/document';

export const DOCUMENT_LABELS: Record<DocumentType, string> = {
  [DocumentType.STUDENT_CONFIRMATION]: 'Student Confirmation',
  [DocumentType.CRIMINAL_RECORD]: 'Criminal Record',
  [DocumentType.INSURANCE]: 'Insurance',
  [DocumentType.RESIDENCE_CARD]: 'Residence Card',
  [DocumentType.PASSPORT]: 'Passport',
  [DocumentType.BIRTH_CERTIFICATE]: 'Birth Certificate',
  [DocumentType.EDUCATION_CERTIFICATE]: 'Education Certificate',
  [DocumentType.MEDICAL_CERTIFICATE]: 'Medical Certificate',
  [DocumentType.PHOTO]: 'Photo',
  [DocumentType.OTHER]: 'Other',
};
