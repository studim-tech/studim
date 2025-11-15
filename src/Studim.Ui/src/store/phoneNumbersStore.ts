import { create } from 'zustand';
import { PhoneNumber, PhoneStatus } from '../types';
import { mockPhoneNumbers } from '../data/mockData';

interface PhoneNumbersState {
  phoneNumbers: PhoneNumber[];
  loading: boolean;
  error: string | null;
  
  // Actions
  setPhoneNumbers: (phoneNumbers: PhoneNumber[]) => void;
  getPhoneById: (id: string) => PhoneNumber | undefined;
  getAvailablePhones: () => PhoneNumber[];
  getPhoneByStudentId: (studentId: string) => PhoneNumber | undefined;
  addPhoneNumber: (phone: Omit<PhoneNumber, 'id' | 'createdAt' | 'updatedAt'>) => void;
  updatePhoneNumber: (id: string, updates: Partial<PhoneNumber>) => void;
  deletePhoneNumber: (id: string) => void;
  assignPhoneToStudent: (phoneId: string, studentId: string) => void;
  unassignPhone: (phoneId: string) => void;
  markPhoneAsLost: (phoneId: string) => void;
  changePhoneStatus: (phoneId: string, status: PhoneStatus) => void;
}

export const usePhoneNumbersStore = create<PhoneNumbersState>((set, get) => ({
  phoneNumbers: mockPhoneNumbers,
  loading: false,
  error: null,
  
  setPhoneNumbers: (phoneNumbers) => set({ phoneNumbers }),
  
  getPhoneById: (id) => {
    return get().phoneNumbers.find((p) => p.id === id);
  },
  
  getAvailablePhones: () => {
    return get().phoneNumbers.filter((p) => p.status === PhoneStatus.IN_STOCK);
  },
  
  getPhoneByStudentId: (studentId) => {
    return get().phoneNumbers.find((p) => p.studentId === studentId);
  },
  
  addPhoneNumber: (phoneData) => {
    const newPhone: PhoneNumber = {
      ...phoneData,
      id: `p${Date.now()}`,
      createdAt: new Date(),
      updatedAt: new Date(),
    };
    set((state) => ({
      phoneNumbers: [...state.phoneNumbers, newPhone],
    }));
  },
  
  updatePhoneNumber: (id, updates) => {
    set((state) => ({
      phoneNumbers: state.phoneNumbers.map((p) =>
        p.id === id ? { ...p, ...updates, updatedAt: new Date() } : p
      ),
    }));
  },
  
  deletePhoneNumber: (id) => {
    set((state) => ({
      phoneNumbers: state.phoneNumbers.filter((p) => p.id !== id),
    }));
  },
  
  assignPhoneToStudent: (phoneId, studentId) => {
    set((state) => ({
      phoneNumbers: state.phoneNumbers.map((p) =>
        p.id === phoneId
          ? {
              ...p,
              studentId,
              status: PhoneStatus.ASSIGNED,
              updatedAt: new Date(),
            }
          : p
      ),
    }));
  },
  
  unassignPhone: (phoneId) => {
    set((state) => ({
      phoneNumbers: state.phoneNumbers.map((p) =>
        p.id === phoneId
          ? {
              ...p,
              studentId: undefined,
              status: PhoneStatus.IN_STOCK,
              updatedAt: new Date(),
            }
          : p
      ),
    }));
  },
  
  markPhoneAsLost: (phoneId) => {
    set((state) => ({
      phoneNumbers: state.phoneNumbers.map((p) =>
        p.id === phoneId
          ? {
              ...p,
              studentId: undefined,
              status: PhoneStatus.LOST,
              updatedAt: new Date(),
            }
          : p
      ),
    }));
  },
  
  changePhoneStatus: (phoneId, status) => {
    set((state) => ({
      phoneNumbers: state.phoneNumbers.map((p) =>
        p.id === phoneId
          ? {
              ...p,
              status,
              updatedAt: new Date(),
            }
          : p
      ),
    }));
  },
}));
