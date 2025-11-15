import { create } from 'zustand';
import { Document, DocumentStatus } from '../types';
import { mockDocuments } from '../data/mockData';
import { getDaysUntil } from '../utils/dateHelpers';

interface DocumentsState {
  documents: Document[];
  loading: boolean;
  error: string | null;
  
  // Actions
  setDocuments: (documents: Document[]) => void;
  getDocumentById: (id: string) => Document | undefined;
  getDocumentsByStudentId: (studentId: string) => Document[];
  getExpiringDocuments: (daysThreshold?: number) => Document[];
  addDocument: (document: Omit<Document, 'id' | 'createdAt' | 'updatedAt'>) => void;
  updateDocument: (id: string, updates: Partial<Document>) => void;
  deleteDocument: (id: string) => void;
}

export const useDocumentsStore = create<DocumentsState>((set, get) => ({
  documents: mockDocuments,
  loading: false,
  error: null,
  
  setDocuments: (documents) => set({ documents }),
  
  getDocumentById: (id) => {
    return get().documents.find((d) => d.id === id);
  },
  
  getDocumentsByStudentId: (studentId) => {
    return get().documents.filter((d) => d.studentId === studentId);
  },
  
  getExpiringDocuments: (daysThreshold = 30) => {
    return get()
      .documents.filter((d) => {
        if (!d.expiryDate || d.status === DocumentStatus.REJECTED) {
          return false;
        }
        const daysLeft = getDaysUntil(d.expiryDate);
        return daysLeft !== null && daysLeft <= daysThreshold && daysLeft >= 0;
      })
      .sort((a, b) => {
        const daysA = getDaysUntil(a.expiryDate!);
        const daysB = getDaysUntil(b.expiryDate!);
        if (daysA === null) return 1;
        if (daysB === null) return -1;
        return daysA - daysB;
      });
  },
  
  addDocument: (documentData) => {
    const newDocument: Document = {
      ...documentData,
      id: `doc${Date.now()}`,
      createdAt: new Date(),
      updatedAt: new Date(),
    };
    set((state) => ({
      documents: [...state.documents, newDocument],
    }));
  },
  
  updateDocument: (id, updates) => {
    set((state) => ({
      documents: state.documents.map((d) =>
        d.id === id ? { ...d, ...updates, updatedAt: new Date() } : d
      ),
    }));
  },
  
  deleteDocument: (id) => {
    set((state) => ({
      documents: state.documents.filter((d) => d.id !== id),
    }));
  },
}));
