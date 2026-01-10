export enum UserRole {
  Student = 1,
  Curator = 2,
}

export interface StudentInfo {
  id: number;
  firstName: string;
  lastName: string;
  status: number;
  statusChangedAt: string;
  createdAt: string;
  updatedAt: string;
}

export interface CuratorInfo {
  id: number;
  firstName: string;
  lastName: string;
  createdAt: string;
  updatedAt: string;
}

export interface UserResponse {
  id: number;
  email: string;
  role: UserRole;
  student: StudentInfo | null;
  curator: CuratorInfo | null;
  lastLoginAt: string;
  createdAt: string;
}

export interface LogoutResponse {
  success: boolean;
  message: string;
}
