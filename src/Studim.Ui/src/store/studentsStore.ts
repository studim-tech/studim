import { create } from 'zustand';
import { Student } from '../types';
import { mockStudents } from '../data/mockData';

interface StudentsState {
  students: Student[];
  loading: boolean;
  error: string | null;
  
  // Actions
  setStudents: (students: Student[]) => void;
  getStudentById: (id: string) => Student | undefined;
  addStudent: (student: Omit<Student, 'id' | 'createdAt' | 'updatedAt'>) => void;
  updateStudent: (id: string, updates: Partial<Student>) => void;
  deleteStudent: (id: string) => void;
  assignPhoneNumber: (studentId: string, phoneId: string) => void;
  removePhoneNumber: (studentId: string) => void;
}

export const useStudentsStore = create<StudentsState>((set, get) => ({
  students: mockStudents,
  loading: false,
  error: null,
  
  setStudents: (students) => set({ students }),
  
  getStudentById: (id) => {
    return get().students.find((s) => s.id === id);
  },
  
  addStudent: (studentData) => {
    const newStudent: Student = {
      ...studentData,
      id: `s${Date.now()}`,
      createdAt: new Date(),
      updatedAt: new Date(),
    };
    set((state) => ({
      students: [...state.students, newStudent],
    }));
  },
  
  updateStudent: (id, updates) => {
    set((state) => ({
      students: state.students.map((s) =>
        s.id === id ? { ...s, ...updates, updatedAt: new Date() } : s
      ),
    }));
  },
  
  deleteStudent: (id) => {
    set((state) => ({
      students: state.students.filter((s) => s.id !== id),
    }));
  },
  
  assignPhoneNumber: (studentId, phoneId) => {
    set((state) => ({
      students: state.students.map((s) =>
        s.id === studentId ? { ...s, phoneNumberId: phoneId, updatedAt: new Date() } : s
      ),
    }));
  },
  
  removePhoneNumber: (studentId) => {
    set((state) => ({
      students: state.students.map((s) =>
        s.id === studentId ? { ...s, phoneNumberId: undefined, updatedAt: new Date() } : s
      ),
    }));
  },
}));
