// Phone Status Enum
export enum PhoneStatus {
  IN_STOCK = 'in_stock',
  ASSIGNED = 'assigned',
  LOST = 'lost',
  BLOCKED = 'blocked',
  INACTIVE = 'inactive',
}

// Phone Type Enum
export enum PhoneType {
  PREPAID = 'prepaid',
  CONTRACT = 'contract',
}

// Phone Number Interface
export interface PhoneNumber {
  id: string;
  number: string;
  operator: string;
  type: PhoneType;
  status: PhoneStatus;
  studentId?: string;
  activatedOn?: Date;
  deactivatedOn?: Date;
  pin?: string;
  puk?: string;
  notes?: string;
  createdAt: Date;
  updatedAt: Date;
}
