import { create } from 'zustand';
import { Visit, VisitStatus, VisitType } from '../types';
import { mockVisits } from '../data/mockData';

interface VisitsState {
  visits: Visit[];
  loading: boolean;
  error: string | null;
  
  // Actions
  setVisits: (visits: Visit[]) => void;
  getVisitById: (id: string) => Visit | undefined;
  getVisitsByStudentId: (studentId: string) => Visit[];
  getUpcomingVisits: () => Visit[];
  getVisitsByType: (type: VisitType) => Visit[];
  addVisit: (visit: Omit<Visit, 'id' | 'createdAt' | 'updatedAt'>) => void;
  updateVisit: (id: string, updates: Partial<Visit>) => void;
  deleteVisit: (id: string) => void;
  completeVisit: (id: string) => void;
  cancelVisit: (id: string) => void;
}

export const useVisitsStore = create<VisitsState>((set, get) => ({
  visits: mockVisits,
  loading: false,
  error: null,
  
  setVisits: (visits) => set({ visits }),
  
  getVisitById: (id) => {
    return get().visits.find((v) => v.id === id);
  },
  
  getVisitsByStudentId: (studentId) => {
    return get().visits.filter((v) => v.studentId === studentId);
  },
  
  getUpcomingVisits: () => {
    const now = new Date();
    return get()
      .visits.filter((v) => {
        return (
          v.status === VisitStatus.BOOKED &&
          v.dateTime &&
          new Date(v.dateTime) > now
        );
      })
      .sort((a, b) => {
        const dateA = a.dateTime ? new Date(a.dateTime).getTime() : 0;
        const dateB = b.dateTime ? new Date(b.dateTime).getTime() : 0;
        return dateA - dateB;
      });
  },
  
  getVisitsByType: (type) => {
    return get().visits.filter((v) => v.type === type);
  },
  
  addVisit: (visitData) => {
    const newVisit: Visit = {
      ...visitData,
      id: `v${Date.now()}`,
      createdAt: new Date(),
      updatedAt: new Date(),
    };
    set((state) => ({
      visits: [...state.visits, newVisit],
    }));
  },
  
  updateVisit: (id, updates) => {
    set((state) => ({
      visits: state.visits.map((v) =>
        v.id === id ? { ...v, ...updates, updatedAt: new Date() } : v
      ),
    }));
  },
  
  deleteVisit: (id) => {
    set((state) => ({
      visits: state.visits.filter((v) => v.id !== id),
    }));
  },
  
  completeVisit: (id) => {
    set((state) => ({
      visits: state.visits.map((v) =>
        v.id === id
          ? { 
              ...v, 
              status: VisitStatus.VISITED, 
              updatedAt: new Date() 
            }
          : v
      ),
    }));
  },
  
  cancelVisit: (id) => {
    set((state) => ({
      visits: state.visits.map((v) =>
        v.id === id
          ? { ...v, status: VisitStatus.CANCELED, updatedAt: new Date() }
          : v
      ),
    }));
  },
}));
