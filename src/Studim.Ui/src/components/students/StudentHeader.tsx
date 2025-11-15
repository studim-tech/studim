import React from 'react';
import { Student, Curator } from '../../types';
import Card from '../ui/Card';
import Badge from '../ui/Badge';
import Button from '../ui/Button';

interface StudentHeaderProps {
  student: Student;
  curator?: Curator;
  onEdit: () => void;
}

const stageLabels: Record<string, string> = {
  application: 'Application',
  contract_payment: 'Contract Payment',
  university_admission: 'University Admission',
  nostrification: 'Nostrification',
  residence_permit: 'Residence Permit',
  arrived_studying: 'Arrived & Studying',
};

export const StudentHeader: React.FC<StudentHeaderProps> = ({
  student,
  curator,
  onEdit,
}) => {
  // Generate initials for avatar
  const initials = `${student.firstName[0]}${student.lastName[0]}`.toUpperCase();

  return (
    <Card className="p-6">
      <div className="flex items-start gap-6">
        {/* Avatar */}
        <div className="flex-shrink-0">
          <div className="w-20 h-20 rounded-full bg-gradient-to-br from-blue-500 to-blue-600 flex items-center justify-center text-white text-2xl font-bold shadow-lg">
            {initials}
          </div>
        </div>

        {/* Main Content */}
        <div className="flex-1">
          {/* Name and Stage */}
          <div className="flex items-start justify-between mb-4">
            <div>
              <h1 className="text-3xl font-bold text-gray-900 mb-2">
                {student.firstName} {student.lastName}
              </h1>
              <Badge variant="info" size="lg">
                {stageLabels[student.currentStage] || student.currentStage}
              </Badge>
            </div>
            <Button variant="outline" onClick={onEdit}>
              <svg className="w-4 h-4 mr-2" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
              </svg>
              Edit Profile
            </Button>
          </div>

          {/* Contact Information Grid */}
          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4 mb-4">
            <div>
              <p className="text-sm font-medium text-gray-600 mb-1">Email</p>
              <p className="text-gray-900">{student.email}</p>
            </div>
            <div>
              <p className="text-sm font-medium text-gray-600 mb-1">Phone</p>
              <p className="text-gray-900">{student.phone}</p>
            </div>
            <div>
              <p className="text-sm font-medium text-gray-600 mb-1">Curator</p>
              <p className="text-gray-900">{curator?.name || '-'}</p>
            </div>
            <div>
              <p className="text-sm font-medium text-gray-600 mb-1">City</p>
              <p className="text-gray-900">{student.city || '-'}</p>
            </div>
            <div>
              <p className="text-sm font-medium text-gray-600 mb-1">University</p>
              <p className="text-gray-900">{student.university || '-'}</p>
            </div>
            <div>
              <p className="text-sm font-medium text-gray-600 mb-1">Study Program</p>
              <p className="text-gray-900">{student.studyProgram || '-'}</p>
            </div>
          </div>

          {/* Parent Information (Collapsible) */}
          {(student.parentsName || student.parentsPhone) && (
            <div className="pt-4 border-t border-gray-200">
              <details className="group">
                <summary className="cursor-pointer font-semibold text-gray-900 mb-2 flex items-center gap-2 hover:text-blue-600 transition-colors">
                  <svg className="w-4 h-4 transform group-open:rotate-90 transition-transform" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 5l7 7-7 7" />
                  </svg>
                  Parent/Guardian Information
                </summary>
                <div className="grid grid-cols-1 md:grid-cols-2 gap-4 mt-3 pl-6">
                  {student.parentsName && (
                    <div>
                      <p className="text-sm font-medium text-gray-600 mb-1">Name</p>
                      <p className="text-gray-900">{student.parentsName}</p>
                    </div>
                  )}
                  {student.parentsPhone && (
                    <div>
                      <p className="text-sm font-medium text-gray-600 mb-1">Phone</p>
                      <p className="text-gray-900">{student.parentsPhone}</p>
                    </div>
                  )}
                </div>
              </details>
            </div>
          )}
        </div>
      </div>
    </Card>
  );
};
