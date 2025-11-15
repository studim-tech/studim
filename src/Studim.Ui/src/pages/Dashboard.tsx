import { useStudentsStore } from '../store/studentsStore';
import { useDocumentsStore } from '../store/documentsStore';
import { useVisitsStore } from '../store/visitsStore';
import { usePhoneNumbersStore } from '../store/phoneNumbersStore';
import Card from '../components/ui/Card';
import Badge from '../components/ui/Badge';
import { Table } from '../components/ui/Table';
import { formatDate, formatDaysLeft, getDaysUntil } from '../utils/dateHelpers';
import { StudentStage } from '../types';
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, PieChart, Pie, Cell } from 'recharts';
import { useNavigate } from 'react-router-dom';

export default function Dashboard() {
  const navigate = useNavigate();
  const students = useStudentsStore((state) => state.students);
  const phoneNumbers = usePhoneNumbersStore((state) => state.phoneNumbers);
  
  // Get expiring documents (next 30 days)
  const expiringDocs = useDocumentsStore((state) => state.getExpiringDocuments(30));
  const urgentDocs = expiringDocs.slice(0, 10);
  
  // Get upcoming visits
  const upcomingVisits = useVisitsStore((state) => state.getUpcomingVisits());
  const nextVisits = upcomingVisits.slice(0, 5);
  
  // Calculate stats
  const totalStudents = students.length;
  const docsExpiringSoon = expiringDocs.length;
  const upcomingVisitsCount = upcomingVisits.length;
  const availablePhones = phoneNumbers.filter(p => p.status === 'in_stock').length;
  
  // Students by stage for chart
  const stageLabels: Record<StudentStage, string> = {
    [StudentStage.APPLICATION]: 'Application',
    [StudentStage.CONTRACT_PAYMENT]: 'Contract Payment',
    [StudentStage.UNIVERSITY_ADMISSION]: 'University Admission',
    [StudentStage.NOSTRIFICATION]: 'Nostrification',
    [StudentStage.RESIDENCE_PERMIT]: 'Residence Permit',
    [StudentStage.ARRIVED_STUDYING]: 'Studying',
  };
  
  const studentsByStage = Object.values(StudentStage).map(stage => ({
    stage: stageLabels[stage],
    count: students.filter(s => s.currentStage === stage).length,
  }));
  
  const COLORS = ['#3b82f6', '#10b981', '#f59e0b', '#ef4444', '#8b5cf6', '#06b6d4'];

  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-bold text-gray-900">Dashboard</h1>
        <p className="text-gray-600 mt-1">Overview of your student management system</p>
      </div>

      {/* Stats Cards */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
        <Card className="p-6">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm font-medium text-gray-600">Total Students</p>
              <p className="text-3xl font-bold text-gray-900 mt-2">{totalStudents}</p>
            </div>
            <div className="p-3 bg-blue-100 rounded-lg">
              <svg className="w-8 h-8 text-blue-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 4.354a4 4 0 110 5.292M15 21H3v-1a6 6 0 0112 0v1zm0 0h6v-1a6 6 0 00-9-5.197M13 7a4 4 0 11-8 0 4 4 0 018 0z" />
              </svg>
            </div>
          </div>
        </Card>

        <Card className="p-6">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm font-medium text-gray-600">Expiring Documents</p>
              <p className="text-3xl font-bold text-orange-600 mt-2">{docsExpiringSoon}</p>
            </div>
            <div className="p-3 bg-orange-100 rounded-lg">
              <svg className="w-8 h-8 text-orange-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
              </svg>
            </div>
          </div>
        </Card>

        <Card className="p-6">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm font-medium text-gray-600">Upcoming Visits</p>
              <p className="text-3xl font-bold text-green-600 mt-2">{upcomingVisitsCount}</p>
            </div>
            <div className="p-3 bg-green-100 rounded-lg">
              <svg className="w-8 h-8 text-green-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M8 7V3m8 4V3m-9 8h10M5 21h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v12a2 2 0 002 2z" />
              </svg>
            </div>
          </div>
        </Card>

        <Card className="p-6">
          <div className="flex items-center justify-between">
            <div>
              <p className="text-sm font-medium text-gray-600">Available Phones</p>
              <p className="text-3xl font-bold text-purple-600 mt-2">{availablePhones}</p>
            </div>
            <div className="p-3 bg-purple-100 rounded-lg">
              <svg className="w-8 h-8 text-purple-600" fill="none" viewBox="0 0 24 24" stroke="currentColor">
                <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M12 18h.01M8 21h8a2 2 0 002-2V5a2 2 0 00-2-2H8a2 2 0 00-2 2v14a2 2 0 002 2z" />
              </svg>
            </div>
          </div>
        </Card>
      </div>

      {/* Charts */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        <Card className="p-6">
          <h2 className="text-lg font-semibold text-gray-900 mb-4">Students by Stage</h2>
          <ResponsiveContainer width="100%" height={300}>
            <BarChart data={studentsByStage}>
              <CartesianGrid strokeDasharray="3 3" />
              <XAxis dataKey="stage" angle={-45} textAnchor="end" height={100} />
              <YAxis />
              <Tooltip />
              <Bar dataKey="count" fill="#3b82f6" />
            </BarChart>
          </ResponsiveContainer>
        </Card>

        <Card className="p-6">
          <h2 className="text-lg font-semibold text-gray-900 mb-4">Stage Distribution</h2>
          <ResponsiveContainer width="100%" height={300}>
            <PieChart>
              <Pie
                data={studentsByStage.filter(s => s.count > 0)}
                cx="50%"
                cy="50%"
                labelLine={false}
                label={(entry) => `${entry.stage} (${entry.count})`}
                outerRadius={80}
                fill="#8884d8"
                dataKey="count"
              >
                {studentsByStage.map((_entry, index) => (
                  <Cell key={`cell-${index}`} fill={COLORS[index % COLORS.length]} />
                ))}
              </Pie>
              <Tooltip />
            </PieChart>
          </ResponsiveContainer>
        </Card>
      </div>

      {/* Expiring Documents */}
      <Card className="p-6">
        <div className="flex items-center justify-between mb-4">
          <h2 className="text-lg font-semibold text-gray-900">Expiring Documents (Next 30 Days)</h2>
          <button
            onClick={() => navigate('/documents/expiring')}
            className="text-sm text-blue-600 hover:text-blue-700 font-medium"
          >
            View All →
          </button>
        </div>
        <Table
          data={urgentDocs}
          columns={[
            {
              key: 'studentId',
              header: 'Student',
              render: (doc) => {
                const student = students.find(s => s.id === doc.studentId);
                return student ? `${student.firstName} ${student.lastName}` : '-';
              },
            },
            {
              key: 'type',
              header: 'Document Type',
              render: (doc) => doc.type.replace(/_/g, ' ').toUpperCase(),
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
          ]}
          emptyMessage="No expiring documents"
        />
      </Card>

      {/* Upcoming Visits */}
      <Card className="p-6">
        <div className="flex items-center justify-between mb-4">
          <h2 className="text-lg font-semibold text-gray-900">Upcoming Visits</h2>
          <button
            onClick={() => navigate('/visits')}
            className="text-sm text-blue-600 hover:text-blue-700 font-medium"
          >
            View All →
          </button>
        </div>
        <Table
          data={nextVisits}
          columns={[
            {
              key: 'studentId',
              header: 'Student',
              render: (visit) => {
                const student = students.find(s => s.id === visit.studentId);
                return student ? `${student.firstName} ${student.lastName}` : '-';
              },
            },
            {
              key: 'type',
              header: 'Type',
              render: (visit) => (
                <Badge variant={visit.type === 'police' ? 'info' : 'success'}>
                  {visit.type.toUpperCase()}
                </Badge>
              ),
            },
            {
              key: 'dateTime',
              header: 'Date & Time',
              render: (visit) => formatDate(visit.dateTime),
            },
            {
              key: 'city',
              header: 'City',
            },
            {
              key: 'status',
              header: 'Status',
              render: (visit) => (
                <Badge variant={visit.status === 'booked' ? 'warning' : 'success'}>
                  {visit.status.replace(/_/g, ' ').toUpperCase()}
                </Badge>
              ),
            },
          ]}
          emptyMessage="No upcoming visits"
        />
      </Card>
    </div>
  );
}
