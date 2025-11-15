import { useState, useMemo } from 'react';
import { useNavigate } from 'react-router-dom';
import { useDocumentsStore } from '../store/documentsStore';
import { useStudentsStore } from '../store/studentsStore';
import { mockCurators } from '../data/mockData';
import Card from '../components/ui/Card';
import Badge from '../components/ui/Badge';
import { Table } from '../components/ui/Table';
import { Select } from '../components/ui/Select';
import Button from '../components/ui/Button';
import { formatDate, formatDaysLeft, getDaysUntil } from '../utils/dateHelpers';
import { DocumentType } from '../types';

export default function ExpiringDocuments() {
  const navigate = useNavigate();
  const students = useStudentsStore((state) => state.students);
  const getExpiringDocuments = useDocumentsStore((state) => state.getExpiringDocuments);
  
  const [daysThreshold, setDaysThreshold] = useState('30');
  const [curatorFilter, setCuratorFilter] = useState('all');
  const [docTypeFilter, setDocTypeFilter] = useState('all');
  
  // Get expiring documents
  const expiringDocs = useMemo(() => {
    const docs = getExpiringDocuments(parseInt(daysThreshold));
    
    return docs.filter(doc => {
      const student = students.find(s => s.id === doc.studentId);
      if (!student) return false;
      
      const matchesCurator = curatorFilter === 'all' || student.curatorId === curatorFilter;
      const matchesType = docTypeFilter === 'all' || doc.type === docTypeFilter;
      
      return matchesCurator && matchesType;
    });
  }, [daysThreshold, curatorFilter, docTypeFilter, getExpiringDocuments, students]);
  
  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-bold text-gray-900">Expiring Documents</h1>
        <p className="text-gray-600 mt-1">
          Monitor and manage documents expiring within {daysThreshold} days
        </p>
      </div>

      {/* Filters */}
      <Card className="p-6">
        <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
          <Select
            label="Days Threshold"
            value={daysThreshold}
            onChange={(e) => setDaysThreshold(e.target.value)}
            options={[
              { value: '7', label: 'Next 7 days' },
              { value: '14', label: 'Next 14 days' },
              { value: '30', label: 'Next 30 days' },
              { value: '60', label: 'Next 60 days' },
              { value: '90', label: 'Next 90 days' },
            ]}
          />
          
          <Select
            label="Curator"
            value={curatorFilter}
            onChange={(e) => setCuratorFilter(e.target.value)}
            options={[
              { value: 'all', label: 'All Curators' },
              ...mockCurators.map(c => ({ value: c.id, label: c.name })),
            ]}
          />
          
          <Select
            label="Document Type"
            value={docTypeFilter}
            onChange={(e) => setDocTypeFilter(e.target.value)}
            options={[
              { value: 'all', label: 'All Types' },
              ...Object.values(DocumentType).map(type => ({
                value: type,
                label: type.replace(/_/g, ' ').toUpperCase(),
              })),
            ]}
          />
          
          <div className="flex items-end">
            <Button 
              variant="outline" 
              onClick={() => {
                setDaysThreshold('30');
                setCuratorFilter('all');
                setDocTypeFilter('all');
              }}
            >
              Reset
            </Button>
          </div>
        </div>
      </Card>

      {/* Documents Table */}
      <Card>
        <div className="p-6">
          <div className="flex items-center justify-between mb-4">
            <h2 className="text-lg font-semibold text-gray-900">
              {expiringDocs.length} Expiring Documents
            </h2>
          </div>
          
          <Table
            data={expiringDocs}
            columns={[
              {
                key: 'studentId',
                header: 'Student',
                render: (doc) => {
                  const student = students.find(s => s.id === doc.studentId);
                  if (!student) return '-';
                  return (
                    <div>
                      <div className="font-medium text-gray-900">
                        {student.firstName} {student.lastName}
                      </div>
                      <div className="text-sm text-gray-500">{student.email}</div>
                    </div>
                  );
                },
              },
              {
                key: 'curator',
                header: 'Curator',
                render: (doc) => {
                  const student = students.find(s => s.id === doc.studentId);
                  if (!student) return '-';
                  const curator = mockCurators.find(c => c.id === student.curatorId);
                  return curator?.name || '-';
                },
              },
              {
                key: 'type',
                header: 'Document Type',
                render: (doc) => (
                  <div className="font-medium">
                    {doc.type.replace(/_/g, ' ').toUpperCase()}
                  </div>
                ),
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
                  const days = getDaysUntil(doc.expiryDate);
                  if (days === null) return '-';
                  
                  let variant: 'success' | 'warning' | 'error' = 'success';
                  if (days < 7) variant = 'error';
                  else if (days < 30) variant = 'warning';
                  
                  return <Badge variant={variant}>{formatDaysLeft(doc.expiryDate)}</Badge>;
                },
              },
              {
                key: 'actions',
                header: 'Actions',
                render: (doc) => {
                  const student = students.find(s => s.id === doc.studentId);
                  return (
                    <Button
                      variant="outline"
                      size="sm"
                      onClick={() => student && navigate(`/students/${student.id}`)}
                    >
                      View Student
                    </Button>
                  );
                },
              },
            ]}
            emptyMessage="No expiring documents found"
          />
        </div>
      </Card>
    </div>
  );
}
