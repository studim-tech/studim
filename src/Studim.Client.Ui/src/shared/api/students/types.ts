// Student-related types matching the backend DTOs

export interface StudentResponse {
  id: number;
  email: string;
  firstName: string;
  lastName: string;
}

// Helper to get full student name
export function getStudentFullName(student: StudentResponse): string {
  const parts = [student.firstName, student.lastName].filter(Boolean);
  return parts.length > 0 ? parts.join(" ") : "Невідомий студент";
}
