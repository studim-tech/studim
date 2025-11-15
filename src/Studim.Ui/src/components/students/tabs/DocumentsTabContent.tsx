import React from 'react';
import { Document } from '../../../types';
import Card from '../../ui/Card';
import Badge from '../../ui/Badge';
import Button from '../../ui/Button';
import { Table } from '../../ui/Table';
import { formatDate, formatDaysLeft, getDaysUntil } from '../../../utils/dateHelpers';

interface DocumentsTabContentProps {
  studentId: string;
  documents: Document[];
  onAddDocument: () => void;
}

export const DocumentsTabContent: React.FC<DocumentsTabContentProps> = ({
  documents,
  onAddDocument,
}) => {
  return (
    <div className="space-y-6">
      <div className="flex justify-between items-center">
        <div>
          <h2 className="text-lg font-semibold text-gray-900">Documents</h2>
          <p className="text-sm text-gray-600 mt-1">
            {documents.length} document{documents.length !== 1 ? 's' : ''} on file
          </p>
        </div>
        <Button onClick={onAddDocument}>
          <svg className="w-4 h-4 mr-2" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 4v16m8-8H4" />
          </svg>
          Add Document
        </Button>
      </div>

      <Card>
        <Table
          data={documents}
          columns={[
            {
              key: 'type',
              header: 'Document Type',
              render: (doc) => (
                <div className="flex items-center gap-2">
                  <svg className="w-5 h-5 text-gray-400" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                    <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
                  </svg>
                  <span className="font-medium">{doc.type.replace(/_/g, ' ').toUpperCase()}</span>
                </div>
              ),
            },
            {
              key: 'status',
              header: 'Status',
              render: (doc) => {
                const variantMap: Record<string, 'success' | 'warning' | 'error' | 'info' | 'neutral'> = {
                  planned: 'neutral',
                  in_process: 'warning',
                  submitted: 'info',
                  accepted: 'success',
                  rejected: 'error',
                };
                return (
                  <Badge variant={variantMap[doc.status] || 'neutral'}>
                    {doc.status.replace(/_/g, ' ').toUpperCase()}
                  </Badge>
                );
              },
            },
            {
              key: 'issueDate',
              header: 'Issue Date',
              render: (doc) => formatDate(doc.issueDate),
            },
            {
              key: 'expiryDate',
              header: 'Expiry Date',
              render: (doc) => formatDate(doc.expiryDate),
            },
            {
              key: 'daysLeft',
              header: 'Days Left',
              render: (doc) => {
                if (!doc.expiryDate) return <span className="text-gray-400">-</span>;
                const days = getDaysUntil(doc.expiryDate);
                if (days === null) return <span className="text-gray-400">-</span>;

                let variant: 'success' | 'warning' | 'error' = 'success';
                if (days < 0) variant = 'error';
                else if (days < 7) variant = 'error';
                else if (days < 30) variant = 'warning';

                return <Badge variant={variant}>{formatDaysLeft(doc.expiryDate)}</Badge>;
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
                    Delete
                  </button>
                </div>
              ),
            },
          ]}
          emptyMessage="No documents found. Click 'Add Document' to get started."
        />
      </Card>
    </div>
  );
};
