import React, { useMemo } from 'react';
import { Student, Document, Visit, PhoneNumber } from '../../../types';
import Card from '../../ui/Card';
import { StageProgressStepper } from '../StageProgressStepper';
import { AlertCard } from '../AlertCard';
import { QuickStatCard } from '../QuickStatCard';
import { ResidenceCard } from '../ResidenceCard';
import { getDaysUntil } from '../../../utils/dateHelpers';

interface OverviewTabContentProps {
  student: Student;
  documents: Document[];
  visits: Visit[];
  phoneNumber?: PhoneNumber;
}

export const OverviewTabContent: React.FC<OverviewTabContentProps> = ({
  student,
  documents,
  visits,
  phoneNumber,
}) => {
  // Calculate expiring documents
  const expiringDocs = useMemo(() => {
    return documents
      .filter(doc => {
        if (!doc.expiryDate) return false;
        const days = getDaysUntil(doc.expiryDate);
        return days !== null && days >= 0 && days <= 30;
      })
      .sort((a, b) => {
        const daysA = getDaysUntil(a.expiryDate!);
        const daysB = getDaysUntil(b.expiryDate!);
        if (daysA === null) return 1;
        if (daysB === null) return -1;
        return daysA - daysB;
      });
  }, [documents]);

  // Get upcoming visits
  const upcomingVisits = useMemo(() => {
    const now = new Date();
    return visits
      .filter(visit => new Date(visit.dateTime) > now && visit.status === 'booked')
      .sort((a, b) => new Date(a.dateTime).getTime() - new Date(b.dateTime).getTime())
      .slice(0, 3);
  }, [visits]);

  const urgentDocs = expiringDocs.filter(doc => {
    const days = getDaysUntil(doc.expiryDate!);
    return days !== null && days < 7;
  });

  return (
    <div className="space-y-6">
      {/* Stage Progress */}
      <Card className="p-6">
        <h2 className="text-lg font-semibold text-gray-900 mb-4">Student Journey Progress</h2>
        <StageProgressStepper currentStage={student.currentStage} />
      </Card>

      {/* Alert Cards */}
      {(urgentDocs.length > 0 || expiringDocs.length > 0 || !phoneNumber || upcomingVisits.length > 0) && (
        <div className="space-y-4">
          {urgentDocs.length > 0 && (
            <AlertCard
              severity="error"
              title={`${urgentDocs.length} Document${urgentDocs.length > 1 ? 's' : ''} Expiring Soon!`}
              icon={
                <svg className="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
                </svg>
              }
              action={{ label: 'View Documents', onClick: () => {} }}
            >
              <ul className="space-y-1 mt-2">
                {urgentDocs.slice(0, 3).map(doc => {
                  const days = getDaysUntil(doc.expiryDate!) ?? 0;
                  return (
                    <li key={doc.id} className="text-sm">
                      • {doc.type.replace(/_/g, ' ')} - {days === 0 ? 'Expires today' : `${days} day${days > 1 ? 's' : ''} left`}
                    </li>
                  );
                })}
              </ul>
            </AlertCard>
          )}

          {expiringDocs.length > urgentDocs.length && (
            <AlertCard
              severity="warning"
              title={`${expiringDocs.length - urgentDocs.length} Document${expiringDocs.length - urgentDocs.length > 1 ? 's' : ''} Expiring Within 30 Days`}
              icon={
                <svg className="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
                </svg>
              }
              action={{ label: 'View All', onClick: () => {} }}
            >
              <p className="text-sm">Review and renew documents before they expire.</p>
            </AlertCard>
          )}

          {!phoneNumber && (
            <AlertCard
              severity="info"
              title="No Slovak Phone Number Assigned"
              icon={
                <svg className="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 18h.01M8 21h8a2 2 0 002-2V5a2 2 0 00-2-2H8a2 2 0 00-2 2v14a2 2 0 002 2z" />
                </svg>
              }
              action={{ label: 'Assign Phone', onClick: () => {} }}
            >
              <p className="text-sm">Assign a Slovak phone number to help the student stay connected.</p>
            </AlertCard>
          )}

          {upcomingVisits.length > 0 && (
            <AlertCard
              severity="info"
              title={`${upcomingVisits.length} Upcoming Visit${upcomingVisits.length > 1 ? 's' : ''}`}
              icon={
                <svg className="w-5 h-5" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
                </svg>
              }
            >
              <ul className="space-y-1 mt-2">
                {upcomingVisits.map(visit => (
                  <li key={visit.id} className="text-sm">
                    • {visit.type === 'police' ? '🚔 Police' : '🏥 Medical'} visit in {visit.city}
                  </li>
                ))}
              </ul>
            </AlertCard>
          )}
        </div>
      )}

      {/* Quick Stats Grid */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
        <QuickStatCard
          label="Total Documents"
          value={documents.length}
          icon={
            <svg className="w-8 h-8" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
            </svg>
          }
        />
        
        <QuickStatCard
          label="Visits Scheduled"
          value={visits.length}
          icon={
            <svg className="w-8 h-8" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
            </svg>
          }
        />
        
        <QuickStatCard
          label="Slovak Phone"
          value={phoneNumber ? 'Assigned' : 'Not Assigned'}
          variant={phoneNumber ? 'success' : 'warning'}
          icon={
            <svg className="w-8 h-8" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 18h.01M8 21h8a2 2 0 002-2V5a2 2 0 00-2-2H8a2 2 0 00-2 2v14a2 2 0 002 2z" />
            </svg>
          }
        />
      </div>

      {/* Residence Card */}
      {student.residence && (
        <ResidenceCard residence={student.residence} />
      )}
    </div>
  );
};
