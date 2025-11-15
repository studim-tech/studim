import React from 'react';
import { PhoneNumber } from '../../../types';
import Card from '../../ui/Card';
import Badge from '../../ui/Badge';
import Button from '../../ui/Button';
import { Table } from '../../ui/Table';
import { formatDate } from '../../../utils/dateHelpers';

interface PhoneTabContentProps {
  studentId: string;
  phoneNumber?: PhoneNumber;
  availablePhones: PhoneNumber[];
  onAssignPhone: () => void;
  onUnassignPhone?: () => void;
  onMarkLost?: () => void;
}

export const PhoneTabContent: React.FC<PhoneTabContentProps> = ({
  phoneNumber,
  availablePhones,
  onAssignPhone,
  onUnassignPhone,
  onMarkLost,
}) => {
  if (phoneNumber) {
    // Student has a phone assigned
    return (
      <div className="space-y-6">
        <Card className="p-6">
          <div className="flex justify-between items-start mb-6">
            <div>
              <h2 className="text-lg font-semibold text-gray-900 mb-1">
                Assigned Slovak Phone Number
              </h2>
              <p className="text-sm text-gray-600">
                This phone number is currently assigned to the student
              </p>
            </div>
            <div className="flex gap-2">
              {onMarkLost && (
                <Button variant="outline" size="sm" onClick={onMarkLost}>
                  Mark as Lost
                </Button>
              )}
              {onUnassignPhone && (
                <Button variant="danger" size="sm" onClick={onUnassignPhone}>
                  Unassign Phone
                </Button>
              )}
            </div>
          </div>

          <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
            <div>
              <p className="text-sm font-medium text-gray-600 mb-2">Phone Number</p>
              <p className="text-2xl font-bold text-gray-900">{phoneNumber.number}</p>
            </div>
            
            <div>
              <p className="text-sm font-medium text-gray-600 mb-2">Operator</p>
              <p className="text-gray-900 text-lg">{phoneNumber.operator}</p>
            </div>
            
            <div>
              <p className="text-sm font-medium text-gray-600 mb-2">Type</p>
              <p className="text-gray-900">{phoneNumber.type.toUpperCase()}</p>
            </div>
            
            <div>
              <p className="text-sm font-medium text-gray-600 mb-2">Status</p>
              <Badge variant="info" size="lg">
                {phoneNumber.status.replace(/_/g, ' ').toUpperCase()}
              </Badge>
            </div>
            
            {phoneNumber.pin && (
              <div>
                <p className="text-sm font-medium text-gray-600 mb-2">PIN Code</p>
                <p className="text-gray-900 font-mono text-lg">{phoneNumber.pin}</p>
              </div>
            )}
            
            {phoneNumber.puk && (
              <div>
                <p className="text-sm font-medium text-gray-600 mb-2">PUK Code</p>
                <p className="text-gray-900 font-mono text-lg">{phoneNumber.puk}</p>
              </div>
            )}
            
            <div>
              <p className="text-sm font-medium text-gray-600 mb-2">Activated On</p>
              <p className="text-gray-900">{formatDate(phoneNumber.activatedOn)}</p>
            </div>
            
            {phoneNumber.deactivatedOn && (
              <div>
                <p className="text-sm font-medium text-gray-600 mb-2">Deactivated On</p>
                <p className="text-gray-900">{formatDate(phoneNumber.deactivatedOn)}</p>
              </div>
            )}
          </div>

          {phoneNumber.notes && (
            <div className="mt-6 pt-6 border-t border-gray-200">
              <p className="text-sm font-medium text-gray-600 mb-2">Notes</p>
              <p className="text-gray-700">{phoneNumber.notes}</p>
            </div>
          )}
        </Card>
      </div>
    );
  }

  // No phone assigned - show assignment UI
  return (
    <div className="space-y-6">
      <Card className="p-6">
        <div className="text-center py-8">
          <svg className="w-16 h-16 text-gray-400 mx-auto mb-4" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 18h.01M8 21h8a2 2 0 002-2V5a2 2 0 00-2-2H8a2 2 0 00-2 2v14a2 2 0 002 2z" />
          </svg>
          <h2 className="text-xl font-semibold text-gray-900 mb-2">
            No Slovak Phone Number Assigned
          </h2>
          <p className="text-gray-600 mb-6 max-w-md mx-auto">
            This student doesn't have a Slovak phone number yet. Assign one from the available pool below.
          </p>
          <Button onClick={onAssignPhone}>
            <svg className="w-4 h-4 mr-2" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 4v16m8-8H4" />
            </svg>
            Assign Phone Number
          </Button>
        </div>
      </Card>

      {availablePhones.length > 0 && (
        <Card>
          <div className="p-6">
            <h3 className="text-lg font-semibold text-gray-900 mb-4">
              Available Phone Numbers ({availablePhones.length})
            </h3>
            <Table
              data={availablePhones.slice(0, 10)}
              columns={[
                {
                  key: 'number',
                  header: 'Phone Number',
                  render: (phone) => (
                    <span className="font-medium">{phone.number}</span>
                  ),
                },
                {
                  key: 'operator',
                  header: 'Operator',
                },
                {
                  key: 'type',
                  header: 'Type',
                  render: (phone) => phone.type.toUpperCase(),
                },
                {
                  key: 'actions',
                  header: 'Actions',
                  render: () => (
                    <Button size="sm" onClick={onAssignPhone}>
                      Assign
                    </Button>
                  ),
                },
              ]}
            />
            {availablePhones.length > 10 && (
              <p className="text-sm text-gray-600 mt-4 text-center">
                Showing 10 of {availablePhones.length} available phones
              </p>
            )}
          </div>
        </Card>
      )}
    </div>
  );
};
