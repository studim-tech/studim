// Visit Type Enum
export enum VisitType {
  POLICE = 'police',
  MEDICAL = 'medical',
}

// Visit Status Enum
export enum VisitStatus {
  BOOKED = 'booked',
  VISITED = 'visited',
  WAITING_FOR_CARD = 'waiting_for_card',
  CARD_RECEIVED = 'card_received',
  CANCELED = 'canceled',
  PASSED = 'passed',
  FAILED = 'failed',
}

// Visit Interface
export interface Visit {
  id: string;
  studentId: string;
  type: VisitType;
  dateTime: Date;
  city: string;
  place?: string;
  pinCode?: string;
  status: VisitStatus;
  notes?: string;
  createdAt: Date;
  updatedAt: Date;
}
