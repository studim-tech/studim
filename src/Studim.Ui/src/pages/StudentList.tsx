import { useState, useMemo } from 'react';
import { useNavigate } from 'react-router-dom';
import { useStudentsStore } from '../store/studentsStore';
import { usePhoneNumbersStore } from '../store/phoneNumbersStore';
import { mockCurators } from '../data/mockData';
import { CITIES } from '../constants/cities';
import Card from '../components/ui/Card';
import Badge from '../components/ui/Badge';
import { Table } from '../components/ui/Table';
import { Input } from '../components/ui/Input';
import { Select } from '../components/ui/Select';
import Button from '../components/ui/Button';
import { StudentStage } from '../types';

export default function StudentList() {
  const navigate = useNavigate();
  const students = useStudentsStore((state) => state.students);
  const phoneNumbers = usePhoneNumbersStore((state) => state.phoneNumbers);
  
  const [searchQuery, setSearchQuery] = useState('');
  const [stageFilter, setStageFilter] = useState('all');
  const [curatorFilter, setCuratorFilter] = useState('all');
  const [cityFilter, setCityFilter] = useState('all');
  
  // Filter students
  const filteredStudents = useMemo(() => {
    return students.filter(student => {
      // Search filter
      const searchLower = searchQuery.toLowerCase();
      const matchesSearch = searchQuery === '' || 
        student.firstName.toLowerCase().includes(searchLower) ||
        student.lastName.toLowerCase().includes(searchLower) ||
        student.email.toLowerCase().includes(searchLower);
      
      // Stage filter
      const matchesStage = stageFilter === 'all' || student.currentStage === stageFilter;
      
      // Curator filter
      const matchesCurator = curatorFilter === 'all' || student.curatorId === curatorFilter;
      
      // City filter
      const matchesCity = cityFilter === 'all' || student.city === cityFilter;
      
      return matchesSearch && matchesStage && matchesCurator && matchesCity;
    });
  }, [students, searchQuery, stageFilter, curatorFilter, cityFilter]);
  
  const resetFilters = () => {
    setSearchQuery('');
    setStageFilter('all');
    setCuratorFilter('all');
    setCityFilter('all');
  };
  
  const stageColors: Record<StudentStage, 'neutral' | 'info' | 'warning' | 'success'> = {
    [StudentStage.APPLICATION]: 'neutral',
    [StudentStage.CONTRACT_PAYMENT]: 'info',
    [StudentStage.UNIVERSITY_ADMISSION]: 'info',
    [StudentStage.NOSTRIFICATION]: 'warning',
    [StudentStage.RESIDENCE_PERMIT]: 'warning',
    [StudentStage.ARRIVED_STUDYING]: 'success',
  };
  
  return (
    <div className="space-y-6">
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-gray-900">Students</h1>
          <p className="text-gray-600 mt-1">
            Showing {filteredStudents.length} of {students.length} students
          </p>
        </div>
        <Button onClick={() => navigate('/students/new')}>
          + Add Student
        </Button>
      </div>

      {/* Filters */}
      <Card className="p-6">
        <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-5 gap-4">
          <Input
            placeholder="Search students..."
            value={searchQuery}
            onChange={(e) => setSearchQuery(e.target.value)}
          />
          
          <Select
            value={stageFilter}
            onChange={(e) => setStageFilter(e.target.value)}
            options={[
              { value: 'all', label: 'All Stages' },
              { value: StudentStage.APPLICATION, label: 'Application' },
              { value: StudentStage.CONTRACT_PAYMENT, label: 'Contract Payment' },
              { value: StudentStage.UNIVERSITY_ADMISSION, label: 'University Admission' },
              { value: StudentStage.NOSTRIFICATION, label: 'Nostrification' },
              { value: StudentStage.RESIDENCE_PERMIT, label: 'Residence Permit' },
              { value: StudentStage.ARRIVED_STUDYING, label: 'Studying' },
            ]}
          />
          
          <Select
            value={curatorFilter}
            onChange={(e) => setCuratorFilter(e.target.value)}
            options={[
              { value: 'all', label: 'All Curators' },
              ...mockCurators.map(c => ({ value: c.id, label: c.name })),
            ]}
          />
          
          <Select
            value={cityFilter}
            onChange={(e) => setCityFilter(e.target.value)}
            options={[
              { value: 'all', label: 'All Cities' },
              ...CITIES.map(city => ({ value: city, label: city })),
            ]}
          />
          
          <Button variant="outline" onClick={resetFilters}>
            Reset Filters
          </Button>
        </div>
      </Card>

      {/* Students Table */}
      <Card>
        <Table
          data={filteredStudents}
          columns={[
            {
              key: 'name',
              header: 'Name',
              render: (student) => (
                <div>
                  <div className="font-medium text-gray-900">
                    {student.firstName} {student.lastName}
                  </div>
                  <div className="text-sm text-gray-500">{student.email}</div>
                </div>
              ),
            },
            {
              key: 'currentStage',
              header: 'Stage',
              render: (student) => (
                <Badge variant={stageColors[student.currentStage]}>
                  {student.currentStage.replace(/_/g, ' ').toUpperCase()}
                </Badge>
              ),
            },
            {
              key: 'curatorId',
              header: 'Curator',
              render: (student) => {
                const curator = mockCurators.find(c => c.id === student.curatorId);
                return curator?.name || '-';
              },
            },
            {
              key: 'city',
              header: 'City / University',
              render: (student) => (
                <div>
                  <div className="text-gray-900">{student.city || '-'}</div>
                  {student.university && (
                    <div className="text-sm text-gray-500">{student.university}</div>
                  )}
                </div>
              ),
            },
            {
              key: 'phone',
              header: 'Phone',
              render: (student) => {
                const phone = phoneNumbers.find(p => p.studentId === student.id);
                return phone ? (
                  <div className="flex items-center gap-1">
                    <span>📱</span>
                    <span className="text-sm">{phone.number}</span>
                  </div>
                ) : (
                  <span className="text-gray-400">-</span>
                );
              },
            },
            {
              key: 'actions',
              header: 'Actions',
              render: (student) => (
                <Button
                  variant="outline"
                  size="sm"
                  onClick={() => navigate(`/students/${student.id}`)}
                >
                  View
                </Button>
              ),
            },
          ]}
          onRowClick={(student) => navigate(`/students/${student.id}`)}
          emptyMessage="No students found matching your filters"
        />
      </Card>
    </div>
  );
}
