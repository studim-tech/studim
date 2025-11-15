import React from 'react';
import { Residence } from '../../types';
import Card from '../ui/Card';
import { formatDate } from '../../utils/dateHelpers';

interface ResidenceCardProps {
  residence: Residence;
  onEdit?: () => void;
  className?: string;
}

export const ResidenceCard: React.FC<ResidenceCardProps> = ({
  residence,
  onEdit,
  className,
}) => {
  return (
    <Card className={className}>
      <div className="p-6">
        <div className="flex items-center justify-between mb-4">
          <h3 className="text-lg font-semibold text-gray-900 flex items-center gap-2">
            <svg className="w-5 h-5 text-gray-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M3 12l2-2m0 0l7-7 7 7M5 10v10a1 1 0 001 1h3m10-11l2 2m-2-2v10a1 1 0 01-1 1h-3m-6 0a1 1 0 001-1v-4a1 1 0 011-1h2a1 1 0 011 1v4a1 1 0 001 1m-6 0h6" />
            </svg>
            Residence
          </h3>
          {onEdit && (
            <button
              onClick={onEdit}
              className="text-sm text-blue-600 hover:text-blue-700 font-medium"
            >
              Edit
            </button>
          )}
        </div>

        <div className="space-y-3">
          <div>
            <p className="text-sm font-medium text-gray-600 mb-1">Address</p>
            <p className="text-gray-900">{residence.address}</p>
          </div>
          
          <div>
            <p className="text-sm font-medium text-gray-600 mb-1">City</p>
            <p className="text-gray-900">{residence.city}</p>
          </div>
          
          {residence.dormName && (
            <div>
              <p className="text-sm font-medium text-gray-600 mb-1">Dormitory</p>
              <p className="text-gray-900">{residence.dormName}</p>
            </div>
          )}
          
          {residence.validFrom && residence.validTo && (
            <div>
              <p className="text-sm font-medium text-gray-600 mb-1">Valid Period</p>
              <p className="text-gray-900">
                {formatDate(residence.validFrom)} - {formatDate(residence.validTo)}
              </p>
            </div>
          )}
        </div>
      </div>
    </Card>
  );
};
