// Payment Status
export type PaymentStatus = 'invoice_sent' | 'partially_paid' | 'paid' | 'debt';

// Payment Interface
export interface Payment {
  id: string;
  studentId: string;
  service: string;
  amount: number;
  currency: string;
  status: PaymentStatus;
  paidOn?: Date;
  notes?: string;
  createdAt: Date;
  updatedAt: Date;
}
