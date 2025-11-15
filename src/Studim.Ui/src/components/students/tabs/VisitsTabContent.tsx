import React from 'react';
import { Student, Visit, VisitType } from '../../../types';
import Card from '../../ui/Card';
import Badge from '../../ui/Badge';
import Button from '../../ui/Button';
import { Table } from '../../ui/Table';
import { ResidenceCard } from '../ResidenceCard';
import { formatDateTime } from '../../../utils/dateHelpers';

interface VisitsTabContentProps {
  student: Student;
  visits: Visit[];
  onBookVisit: () => void;
}

export const VisitsTabContent: React.FC<VisitsTabContentProps> = ({
  student,
  visits,
  onBookVisit,
}) => {
  return (
    <div className="space-y-6">
      {/* Residence Information */}
      {student.residence && <ResidenceCard residence={student.residence} />}

      {/* Visits Section */}
      <div>
        <div className="flex justify-between items-center mb-4">
          <div>
            <h2 className="text-lg font-semibold text-gray-900">Police & Medical Visits</h2>
            <p className="text-sm text-gray-600 mt-1">
              {visits.length} visit{visits.length !== 1 ? 's' : ''} scheduled
            </p>
          </div>
          <Button onClick={onBookVisit}>
            <svg className="w-4 h-4 mr-2" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 4v16m8-8H4" />
            </svg>
            Book Visit
          </Button>
        </div>

        <Card>
          <Table
            data={visits}
            columns={[
              {
                key: 'type',
                header: 'Type',
                render: (visit) => (
                  <Badge variant={visit.type === VisitType.POLICE ? 'info' : 'success'}>
                    {visit.type === VisitType.POLICE ? '🚔 POLICE' : '🏥 MEDICAL'}
                  </Badge>
                ),
              },
              {
                key: 'dateTime',
                header: 'Date & Time',
                render: (visit) => formatDateTime(visit.dateTime),
              },
              {
                key: 'city',
                header: 'City',
              },
              {
                key: 'place',
                header: 'Place',
                render: (visit) => visit.place || <span className="text-gray-400">-</span>,
              },
              {
                key: 'pinCode',
                header: 'PIN Code',
                render: (visit) => visit.pinCode ? (
                  <span className="font-mono text-sm">{visit.pinCode}</span>
                ) : (
                  <span className="text-gray-400">-</span>
                ),
              },
              {
                key: 'status',
                header: 'Status',
                render: (visit) => {
                  const variantMap: Record<string, 'success' | 'warning' | 'error' | 'info' | 'neutral'> = {
                    booked: 'warning',
                    visited: 'info',
                    waiting_for_card: 'warning',
                    card_received: 'success',
                    canceled: 'error',
                    passed: 'success',
                    failed: 'error',
                  };
                  return (
                    <Badge variant={variantMap[visit.status] || 'neutral'}>
                      {visit.status.replace(/_/g, ' ').toUpperCase()}
                    </Badge>
                  );
                },
              },
              {
                key: 'actions',
                header: 'Actions',
                render: () => (
                  <div className="flex gap-2">
                    <button className="text-blue-600 hover:text-blue-700 text-sm font-medium">
                      Edit
                    </button>
                    <button className="text-red-600 hover:text-red-700 text-sm font-medium">
                      Cancel
                    </button>
                  </div>
                ),
              },
            ]}
            emptyMessage="No visits scheduled. Click 'Book Visit' to schedule one."
          />
        </Card>
      </div>
    </div>
  );
};
