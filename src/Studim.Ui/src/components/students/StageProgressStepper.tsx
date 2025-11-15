import React from 'react';
import { StudentStage } from '../../types';
import Badge from '../ui/Badge';

interface StageProgressStepperProps {
  currentStage: StudentStage;
  className?: string;
}

const stageLabels: Record<StudentStage, string> = {
  [StudentStage.APPLICATION]: 'Application',
  [StudentStage.CONTRACT_PAYMENT]: 'Contract Payment',
  [StudentStage.UNIVERSITY_ADMISSION]: 'University Admission',
  [StudentStage.NOSTRIFICATION]: 'Nostrification',
  [StudentStage.RESIDENCE_PERMIT]: 'Residence Permit',
  [StudentStage.ARRIVED_STUDYING]: 'Arrived & Studying',
};

export const StageProgressStepper: React.FC<StageProgressStepperProps> = ({
  currentStage,
  className = '',
}) => {
  const stages = Object.values(StudentStage);
  const currentIndex = stages.indexOf(currentStage);

  return (
    <div className={className}>
      <div className="space-y-4">
        {stages.map((stage, index) => {
          const isCurrent = currentStage === stage;
          const isCompleted = index < currentIndex;
          const isPending = index > currentIndex;

          return (
            <div key={stage} className="flex items-center gap-4">
              {/* Stage Circle */}
              <div className="relative flex items-center">
                <div
                  className={`
                    w-10 h-10 rounded-full flex items-center justify-center font-semibold text-sm
                    transition-all duration-200
                    ${
                      isCompleted
                        ? 'bg-green-500 text-white shadow-md'
                        : isCurrent
                        ? 'bg-blue-500 text-white shadow-lg ring-4 ring-blue-100'
                        : 'bg-gray-200 text-gray-500'
                    }
                  `}
                >
                  {isCompleted ? (
                    <svg className="w-6 h-6" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                      <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={3} d="M5 13l4 4L19 7" />
                    </svg>
                  ) : (
                    index + 1
                  )}
                </div>
                
                {/* Connecting Line */}
                {index < stages.length - 1 && (
                  <div
                    className={`
                      absolute left-5 top-10 w-0.5 h-8
                      ${isCompleted ? 'bg-green-300' : 'bg-gray-200'}
                    `}
                  />
                )}
              </div>

              {/* Stage Info */}
              <div className="flex-1">
                <div
                  className={`
                    font-medium text-base
                    ${isCurrent ? 'text-blue-600' : isCompleted ? 'text-gray-900' : 'text-gray-500'}
                  `}
                >
                  {stageLabels[stage]}
                </div>
                {isCurrent && (
                  <p className="text-sm text-gray-500 mt-0.5">Currently in progress</p>
                )}
                {isCompleted && (
                  <p className="text-sm text-green-600 mt-0.5">Completed</p>
                )}
                {isPending && (
                  <p className="text-sm text-gray-400 mt-0.5">Not started</p>
                )}
              </div>

              {/* Status Badge */}
              <div>
                {isCurrent && <Badge variant="info">Current</Badge>}
                {isCompleted && <Badge variant="success">Completed</Badge>}
              </div>
            </div>
          );
        })}
      </div>
    </div>
  );
};
