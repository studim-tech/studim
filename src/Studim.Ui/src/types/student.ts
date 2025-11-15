// Student Stage Enum
export enum StudentStage {
  APPLICATION = 'application',
  CONTRACT_PAYMENT = 'contract_payment',
  UNIVERSITY_ADMISSION = 'university_admission',
  NOSTRIFICATION = 'nostrification',
  RESIDENCE_PERMIT = 'residence_permit',
  ARRIVED_STUDYING = 'arrived_studying',
}

// Stage Progress Status
export type StageStatus = 'not_started' | 'in_progress' | 'completed';

// Stage Progress Interface
export interface StageProgress {
  stage: StudentStage;
  status: StageStatus;
  startedAt?: Date;
  completedAt?: Date;
  notes?: string;
}

// Residence Information
export interface Residence {
  address: string;
  city: string;
  dormName?: string;
  validFrom?: Date;
  validTo?: Date;
}

// Student Interface
export interface Student {
  id: string;
  firstName: string;
  lastName: string;
  email: string;
  phone: string;
  parentsName?: string;
  parentsPhone?: string;
  currentStage: StudentStage;
  curatorId: string;
  city?: string;
  university?: string;
  studyProgram?: string;
  residence?: Residence;
  phoneNumberId?: string;
  stages?: StageProgress[];
  createdAt: Date;
  updatedAt: Date;
}

// Curator Interface
export interface Curator {
  id: string;
  name: string;
  email: string;
  avatar?: string;
}
