export type StudentStage = 
  | 'ЗАЯВА'
  | 'ЗАРАХУВАННЯ'
  | 'ПЕРЕЇЗД'
  | 'ЛЕГАЛІЗАЦІЯ'
  | 'АРХІВ';

export type DocumentStatus = 'Planned' | 'In process' | 'Submitted' | 'Accepted' | 'Rejected';
export type VisitStatus = 'Booked' | 'Visited' | 'Waiting for card' | 'Card received' | 'Canceled';
export type PhoneStatus = 'In stock' | 'Assigned' | 'Lost' | 'Blocked' | 'Inactive';
export type PaymentStatus = 'Invoice sent' | 'Partially paid' | 'Paid' | 'Debt';

export interface Student {
  id: string;
  name: string;
  email: string;
  phone: string;
  parentName: string;
  parentPhone: string;
  city: string;
  university: string;
  program: string;
  curator: string;
  stage: StudentStage;
  hasExpiringDocs: boolean;
  hasSlovakPhone: boolean;
}

export interface Document {
  id: string;
  studentId: string;
  studentName: string;
  curator: string;
  type: string;
  status: DocumentStatus;
  issueDate: string;
  expiryDate: string;
  notes?: string;
}

export interface Visit {
  id: string;
  studentId: string;
  studentName: string;
  curator: string;
  type: 'Police' | 'Medical';
  dateTime: string;
  city: string;
  status: VisitStatus;
  pinCode?: string;
  notes?: string;
}

export interface PhoneNumber {
  id: string;
  number: string;
  status: PhoneStatus;
  studentId?: string;
  studentName?: string;
  operator: string;
  type: 'Prepaid' | 'Contract';
  activatedOn?: string;
  deactivatedOn?: string;
  pin?: string;
  puk?: string;
  notes?: string;
}

export interface Payment {
  id: string;
  studentId: string;
  service: string;
  amount: number;
  status: PaymentStatus;
  paidOn?: string;
  notes?: string;
}

export const students: Student[] = [
  {
    id: '1',
    name: 'Olena Kovalenko',
    email: 'olena.k@example.com',
    phone: '+380 67 123 4567',
    parentName: 'Iryna Kovalenko',
    parentPhone: '+380 67 765 4321',
    city: 'Bratislava',
    university: 'Comenius University',
    program: 'Computer Science',
    curator: 'Maria Novak',
    stage: 'ПЕРЕЇЗД',
    hasExpiringDocs: true,
    hasSlovakPhone: true,
  },
  {
    id: '2',
    name: 'Dmytro Shevchenko',
    email: 'dmytro.s@example.com',
    phone: '+380 63 234 5678',
    parentName: 'Petro Shevchenko',
    parentPhone: '+380 63 876 5432',
    city: 'Košice',
    university: 'Technical University of Košice',
    program: 'Mechanical Engineering',
    curator: 'Jana Horváth',
    stage: 'ЗАРАХУВАННЯ',
    hasExpiringDocs: false,
    hasSlovakPhone: true,
  },
  {
    id: '3',
    name: 'Kateryna Melnyk',
    email: 'kateryna.m@example.com',
    phone: '+380 95 345 6789',
    parentName: 'Oksana Melnyk',
    parentPhone: '+380 95 987 6543',
    city: 'Bratislava',
    university: 'Slovak University of Technology',
    program: 'Architecture',
    curator: 'Maria Novak',
    stage: 'АРХІВ',
    hasExpiringDocs: true,
    hasSlovakPhone: true,
  },
  {
    id: '4',
    name: 'Andriy Bondarenko',
    email: 'andriy.b@example.com',
    phone: '+380 50 456 7890',
    parentName: 'Svitlana Bondarenko',
    parentPhone: '+380 50 098 7654',
    city: 'Žilina',
    university: 'University of Žilina',
    program: 'Business Administration',
    curator: 'Peter Kováč',
    stage: 'ЗАЯВА',
    hasExpiringDocs: false,
    hasSlovakPhone: false,
  },
  {
    id: '5',
    name: 'Yulia Tkachenko',
    email: 'yulia.t@example.com',
    phone: '+380 66 567 8901',
    parentName: 'Viktor Tkachenko',
    parentPhone: '+380 66 109 8765',
    city: 'Bratislava',
    university: 'Comenius University',
    program: 'Medicine',
    curator: 'Maria Novak',
    stage: 'ПЕРЕЇЗД',
    hasExpiringDocs: true,
    hasSlovakPhone: true,
  },
  {
    id: '6',
    name: 'Maksym Kravchenko',
    email: 'maksym.k@example.com',
    phone: '+380 73 678 9012',
    parentName: 'Natalia Kravchenko',
    parentPhone: '+380 73 210 9876',
    city: 'Nitra',
    university: 'Slovak University of Agriculture',
    program: 'Agricultural Engineering',
    curator: 'Jana Horváth',
    stage: 'ЗАЯВА',
    hasExpiringDocs: false,
    hasSlovakPhone: false,
  },
];

export const documents: Document[] = [
  {
    id: 'd1',
    studentId: '1',
    studentName: 'Olena Kovalenko',
    curator: 'Maria Novak',
    type: 'Student Confirmation',
    status: 'Accepted',
    issueDate: '2024-09-01',
    expiryDate: '2024-12-20',
    notes: 'Valid for winter semester',
  },
  {
    id: 'd2',
    studentId: '1',
    studentName: 'Olena Kovalenko',
    curator: 'Maria Novak',
    type: 'Criminal Record',
    status: 'Accepted',
    issueDate: '2024-08-15',
    expiryDate: '2024-11-25',
    notes: 'Needs renewal soon',
  },
  {
    id: 'd3',
    studentId: '3',
    studentName: 'Kateryna Melnyk',
    curator: 'Maria Novak',
    type: 'Health Insurance',
    status: 'Accepted',
    issueDate: '2024-09-01',
    expiryDate: '2024-12-01',
    notes: 'Union insurance',
  },
  {
    id: 'd4',
    studentId: '5',
    studentName: 'Yulia Tkachenko',
    curator: 'Maria Novak',
    type: 'Residence Card',
    status: 'In process',
    issueDate: '2024-10-01',
    expiryDate: '2024-11-30',
    notes: 'Waiting for approval',
  },
  {
    id: 'd5',
    studentId: '2',
    studentName: 'Dmytro Shevchenko',
    curator: 'Jana Horváth',
    type: 'Student Visa',
    status: 'Accepted',
    issueDate: '2024-08-01',
    expiryDate: '2025-08-01',
  },
];

export const visits: Visit[] = [
  {
    id: 'v1',
    studentId: '1',
    studentName: 'Olena Kovalenko',
    curator: 'Maria Novak',
    type: 'Police',
    dateTime: '2024-11-15 10:00',
    city: 'Bratislava',
    status: 'Booked',
    pinCode: 'A1B2C3',
    notes: 'Bring passport and confirmation',
  },
  {
    id: 'v2',
    studentId: '5',
    studentName: 'Yulia Tkachenko',
    curator: 'Maria Novak',
    type: 'Medical',
    dateTime: '2024-11-14 14:30',
    city: 'Bratislava',
    status: 'Booked',
    notes: 'General health check',
  },
  {
    id: 'v3',
    studentId: '3',
    studentName: 'Kateryna Melnyk',
    curator: 'Maria Novak',
    type: 'Police',
    dateTime: '2024-11-10 09:00',
    city: 'Bratislava',
    status: 'Visited',
    pinCode: 'X9Y8Z7',
  },
  {
    id: 'v4',
    studentId: '2',
    studentName: 'Dmytro Shevchenko',
    curator: 'Jana Horváth',
    type: 'Medical',
    dateTime: '2024-11-16 11:00',
    city: 'Košice',
    status: 'Booked',
  },
];

export const phoneNumbers: PhoneNumber[] = [
  {
    id: 'p1',
    number: '+421 901 234 567',
    status: 'Assigned',
    studentId: '1',
    studentName: 'Olena Kovalenko',
    operator: 'Orange',
    type: 'Prepaid',
    activatedOn: '2024-09-01',
    pin: '1234',
    puk: '12345678',
  },
  {
    id: 'p2',
    number: '+421 902 345 678',
    status: 'Assigned',
    studentId: '2',
    studentName: 'Dmytro Shevchenko',
    operator: 'O2',
    type: 'Prepaid',
    activatedOn: '2024-09-05',
    pin: '5678',
    puk: '87654321',
  },
  {
    id: 'p3',
    number: '+421 903 456 789',
    status: 'In stock',
    operator: 'Telekom',
    type: 'Prepaid',
    notes: 'Ready for new student',
  },
  {
    id: 'p4',
    number: '+421 904 567 890',
    status: 'Assigned',
    studentId: '3',
    studentName: 'Kateryna Melnyk',
    operator: 'Orange',
    type: 'Contract',
    activatedOn: '2024-08-20',
    pin: '9012',
    puk: '09876543',
  },
  {
    id: 'p5',
    number: '+421 905 678 901',
    status: 'Lost',
    operator: 'O2',
    type: 'Prepaid',
    activatedOn: '2024-07-15',
    deactivatedOn: '2024-10-20',
    notes: 'Reported lost by previous student',
  },
  {
    id: 'p6',
    number: '+421 906 789 012',
    status: 'Assigned',
    studentId: '5',
    studentName: 'Yulia Tkachenko',
    operator: 'Telekom',
    type: 'Prepaid',
    activatedOn: '2024-09-10',
    pin: '3456',
    puk: '34567890',
  },
  {
    id: 'p7',
    number: '+421 907 890 123',
    status: 'In stock',
    operator: 'Orange',
    type: 'Prepaid',
  },
  {
    id: 'p8',
    number: '+421 908 901 234',
    status: 'Blocked',
    operator: 'O2',
    type: 'Prepaid',
    activatedOn: '2024-06-01',
    deactivatedOn: '2024-10-01',
    notes: 'Blocked due to unpaid bills',
  },
];

export const payments: Payment[] = [
  {
    id: 'pay1',
    studentId: '1',
    service: 'Program Enrollment',
    amount: 1200,
    status: 'Paid',
    paidOn: '2024-08-15',
  },
  {
    id: 'pay2',
    studentId: '1',
    service: 'Slovak Language Course',
    amount: 400,
    status: 'Paid',
    paidOn: '2024-09-01',
  },
  {
    id: 'pay3',
    studentId: '2',
    service: 'Program Enrollment',
    amount: 1200,
    status: 'Partially paid',
    notes: 'Paid 600€ out of 1200€',
  },
  {
    id: 'pay4',
    studentId: '3',
    service: 'Program Enrollment',
    amount: 1200,
    status: 'Paid',
    paidOn: '2024-08-01',
  },
  {
    id: 'pay5',
    studentId: '4',
    service: 'Program Enrollment',
    amount: 1200,
    status: 'Invoice sent',
  },
];

export function getDaysUntilExpiry(expiryDate: string): number {
  const today = new Date();
  const expiry = new Date(expiryDate);
  const diffTime = expiry.getTime() - today.getTime();
  const diffDays = Math.ceil(diffTime / (1000 * 60 * 60 * 24));
  return diffDays;
}

export function getExpiryColor(days: number): string {
  if (days < 0) return 'text-red-600';
  if (days <= 7) return 'text-red-600';
  if (days <= 30) return 'text-orange-600';
  return 'text-neutral-600';
}

export function getStageColor(stage: StudentStage): string {
  const colors: Record<StudentStage, string> = {
    'ЗАЯВА': 'bg-neutral-100 text-neutral-700',
    'ЗАРАХУВАННЯ': 'bg-blue-100 text-blue-700',
    'ПЕРЕЇЗД': 'bg-orange-100 text-orange-700',
    'ЛЕГАЛІЗАЦІЯ': 'bg-purple-100 text-purple-700',
    'АРХІВ': 'bg-neutral-200 text-neutral-600',
  };
  return colors[stage];
}

export function getPhoneStatusColor(status: PhoneStatus): string {
  const colors: Record<PhoneStatus, string> = {
    'In stock': 'bg-blue-100 text-blue-700',
    'Assigned': 'bg-green-100 text-green-700',
    'Lost': 'bg-red-100 text-red-700',
    'Blocked': 'bg-orange-100 text-orange-700',
    'Inactive': 'bg-neutral-100 text-neutral-700',
  };
  return colors[status];
}

export function getDocumentStatusColor(status: DocumentStatus): string {
  const colors: Record<DocumentStatus, string> = {
    'Planned': 'bg-neutral-100 text-neutral-700',
    'In process': 'bg-blue-100 text-blue-700',
    'Submitted': 'bg-yellow-100 text-yellow-700',
    'Accepted': 'bg-green-100 text-green-700',
    'Rejected': 'bg-red-100 text-red-700',
  };
  return colors[status];
}

export function getVisitStatusColor(status: VisitStatus): string {
  const colors: Record<VisitStatus, string> = {
    'Booked': 'bg-blue-100 text-blue-700',
    'Visited': 'bg-purple-100 text-purple-700',
    'Waiting for card': 'bg-yellow-100 text-yellow-700',
    'Card received': 'bg-green-100 text-green-700',
    'Canceled': 'bg-red-100 text-red-700',
  };
  return colors[status];
}