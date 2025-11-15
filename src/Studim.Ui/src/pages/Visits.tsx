import { useState, useMemo } from 'react';
import { useNavigate } from 'react-router-dom';
import { useVisitsStore } from '../store/visitsStore';
import { useStudentsStore } from '../store/studentsStore';
import { CITIES } from '../constants/cities';
import Card from '../components/ui/Card';
import Badge from '../components/ui/Badge';
import { Table } from '../components/ui/Table';
import { Select } from '../components/ui/Select';
import Button from '../components/ui/Button';
import { formatDateTime } from '../utils/dateHelpers';
import { VisitType, VisitStatus } from '../types';

export default function Visits() {
  const navigate = useNavigate();
  const students = useStudentsStore((state) => state.students);
  const visits = useVisitsStore((state) => state.visits);
  
  const [typeFilter, setTypeFilter] = useState('all');
  const [statusFilter, setStatusFilter] = useState('all');
  const [cityFilter, setCityFilter] = useState('all');
  
  // Filter visits
  const filteredVisits = useMemo(() => {
    return visits.filter(visit => {
      const matchesType = typeFilter === 'all' || visit.type === typeFilter;
      const matchesStatus = statusFilter === 'all' || visit.status === statusFilter;
      const matchesCity = cityFilter === 'all' || visit.city === cityFilter;
      
      return matchesType && matchesStatus && matchesCity;
    }).sort((a, b) => {
      // Sort by date descending (newest first)
      return new Date(b.dateTime).getTime() - new Date(a.dateTime).getTime();
    });
  }, [visits, typeFilter, statusFilter, cityFilter]);
  
  const getStatusVariant = (status: VisitStatus): 'success' | 'warning' | 'error' | 'info' | 'neutral' => {
    switch (status) {
      case VisitStatus.CARD_RECEIVED:
      case VisitStatus.PASSED:
        return 'success';
      case VisitStatus.BOOKED:
      case VisitStatus.WAITING_FOR_CARD:
        return 'warning';
      case VisitStatus.CANCELED:
      case VisitStatus.FAILED:
        return 'error';
      case VisitStatus.VISITED:
        return 'info';
      default:
        return 'neutral';
    }
  };
  
  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Police & Medical Visits</h1>
          <p className="text-gray-600 mt-1">
            Showing {filteredVisits.length} of {visits.length} visits
          </p>
        </div>
        <Button onClick={() => navigate('/visits/new')}>
          + Book Visit
        </Button>
      </div>

      {/* Filters */}
      <Card className="p-6">
        <div className="grid grid-cols-1 md:grid-cols-4 gap-4">
          <Select
            label="Visit Type"
            value={typeFilter}
            onChange={(e) => setTypeFilter(e.target.value)}
            options={[
              { value: 'all', label: 'All Types' },
              { value: VisitType.POLICE, label: 'Police' },
              { value: VisitType.MEDICAL, label: 'Medical' },
            ]}
          />
          
          <Select
            label="Status"
            value={statusFilter}
            onChange={(e) => setStatusFilter(e.target.value)}
            options={[
              { value: 'all', label: 'All Statuses' },
              { value: VisitStatus.BOOKED, label: 'Booked' },
              { value: VisitStatus.VISITED, label: 'Visited' },
              { value: VisitStatus.WAITING_FOR_CARD, label: 'Waiting for Card' },
              { value: VisitStatus.CARD_RECEIVED, label: 'Card Received' },
              { value: VisitStatus.PASSED, label: 'Passed' },
              { value: VisitStatus.FAILED, label: 'Failed' },
              { value: VisitStatus.CANCELED, label: 'Canceled' },
            ]}
          />
          
          <Select
            label="City"
            value={cityFilter}
            onChange={(e) => setCityFilter(e.target.value)}
            options={[
              { value: 'all', label: 'All Cities' },
              ...CITIES.map(city => ({ value: city, label: city })),
            ]}
          />
          
          <div className="flex items-end">
            <Button 
              variant="outline" 
              onClick={() => {
                setTypeFilter('all');
                setStatusFilter('all');
                setCityFilter('all');
              }}
            >
              Reset Filters
            </Button>
          </div>
        </div>
      </Card>

      {/* Visits Table */}
      <Card>
        <Table
          data={filteredVisits}
          columns={[
            {
              key: 'studentId',
              header: 'Student',
              render: (visit) => {
                const student = students.find(s => s.id === visit.studentId);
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
              key: 'type',
              header: 'Type',
              render: (visit) => (
                <Badge variant={visit.type === VisitType.POLICE ? 'info' : 'success'}>
                  {visit.type.toUpperCase()}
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
              render: (visit) => visit.place || '-',
            },
            {
              key: 'status',
              header: 'Status',
              render: (visit) => (
                <Badge variant={getStatusVariant(visit.status)}>
                  {visit.status.replace(/_/g, ' ').toUpperCase()}
                </Badge>
              ),
            },
            {
              key: 'actions',
              header: 'Actions',
              render: (visit) => {
                const student = students.find(s => s.id === visit.studentId);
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
          emptyMessage="No visits found"
        />
      </Card>
    </div>
  );
}
