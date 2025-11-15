import { StudentStage } from '../types/student';

export const STAGE_LABELS: Record<StudentStage, string> = {
  [StudentStage.APPLICATION]: 'Application',
  [StudentStage.CONTRACT_PAYMENT]: 'Contract & Payment',
  [StudentStage.UNIVERSITY_ADMISSION]: 'University Admission',
  [StudentStage.NOSTRIFICATION]: 'Nostrification',
  [StudentStage.RESIDENCE_PERMIT]: 'Residence Permit',
  [StudentStage.ARRIVED_STUDYING]: 'Arrived & Studying',
};

export const STAGE_COLORS: Record<StudentStage, string> = {
  [StudentStage.APPLICATION]: 'bg-indigo-100 text-indigo-700 border-indigo-200',
  [StudentStage.CONTRACT_PAYMENT]: 'bg-purple-100 text-purple-700 border-purple-200',
  [StudentStage.UNIVERSITY_ADMISSION]: 'bg-blue-100 text-blue-700 border-blue-200',
  [StudentStage.NOSTRIFICATION]: 'bg-cyan-100 text-cyan-700 border-cyan-200',
  [StudentStage.RESIDENCE_PERMIT]: 'bg-green-100 text-green-700 border-green-200',
  [StudentStage.ARRIVED_STUDYING]: 'bg-lime-100 text-lime-700 border-lime-200',
};

export const STAGE_ORDER = [
  StudentStage.APPLICATION,
  StudentStage.CONTRACT_PAYMENT,
  StudentStage.UNIVERSITY_ADMISSION,
  StudentStage.NOSTRIFICATION,
  StudentStage.RESIDENCE_PERMIT,
  StudentStage.ARRIVED_STUDYING,
];
