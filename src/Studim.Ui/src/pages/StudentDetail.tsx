import { useParams, useNavigate } from 'react-router-dom';
import { useStudentsStore } from '../store/studentsStore';
import { useDocumentsStore } from '../store/documentsStore';
import { useVisitsStore } from '../store/visitsStore';
import { usePhoneNumbersStore } from '../store/phoneNumbersStore';
import { mockCurators } from '../data/mockData';
import Card from '../components/ui/Card';
import Badge from '../components/ui/Badge';
import { Table } from '../components/ui/Table';
import { Tabs } from '../components/ui/Tabs';
import Button from '../components/ui/Button';
import { formatDate, formatDaysLeft, getDaysUntil } from '../utils/dateHelpers';
import { StudentStage, VisitType } from '../types';

export default function StudentDetail() {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  
  const student = useStudentsStore((state) => state.getStudentById(id || ''));
  const documents = useDocumentsStore((state) => state.getDocumentsByStudentId(id || ''));
  const visits = useVisitsStore((state) => state.getVisitsByStudentId(id || ''));
  const phoneNumber = usePhoneNumbersStore((state) => state.getPhoneByStudentId(id || ''));
  const availablePhones = usePhoneNumbersStore((state) => state.getAvailablePhones());
  
  if (!student) {
    return (
      <div className="flex flex-col items-center justify-center h-96">
        <h2 className="text-2xl font-bold text-gray-900 mb-4">Student Not Found</h2>
        <p className="text-gray-600 mb-6">The student you're looking for doesn't exist.</p>
        <Button onClick={() => navigate('/students')}>← Back to Students</Button>
      </div>
    );
  }
  
  const curator = mockCurators.find(c => c.id === student.curatorId);
  
  const stageLabels: Record<StudentStage, string> = {
    [StudentStage.APPLICATION]: 'Application',
    [StudentStage.CONTRACT_PAYMENT]: 'Contract Payment',
    [StudentStage.UNIVERSITY_ADMISSION]: 'University Admission',
    [StudentStage.NOSTRIFICATION]: 'Nostrification',
    [StudentStage.RESIDENCE_PERMIT]: 'Residence Permit',
    [StudentStage.ARRIVED_STUDYING]: 'Arrived & Studying',
  };
  
  return (
    <div className="space-y-6">
      {/* Back Button */}
      <Button variant="outline" onClick={() => navigate('/students')}>
        ← Back to Students
      </Button>
      
      {/* Header Card */}
      <Card className="p-6">
        <div className="flex items-start justify-between">
          <div className="flex-1">
            <h1 className="text-3xl font-bold text-gray-900">
              {student.firstName} {student.lastName}
            </h1>
            <div className="mt-4 grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-4">
              <div>
                <p className="text-sm text-gray-600">Email</p>
                <p className="text-gray-900">{student.email}</p>
              </div>
              <div>
                <p className="text-sm text-gray-600">Phone</p>
                <p className="text-gray-900">{student.phone}</p>
              </div>
              <div>
                <p className="text-sm text-gray-600">Current Stage</p>
                <Badge variant="info" className="mt-1">
                  {stageLabels[student.currentStage]}
                </Badge>
              </div>
              <div>
                <p className="text-sm text-gray-600">Curator</p>
                <p className="text-gray-900">{curator?.name || '-'}</p>
              </div>
              <div>
                <p className="text-sm text-gray-600">City / University</p>
                <p className="text-gray-900">{student.city || '-'}</p>
                {student.university && (
                  <p className="text-sm text-gray-500">{student.university}</p>
                )}
              </div>
              <div>
                <p className="text-sm text-gray-600">Study Program</p>
                <p className="text-gray-900">{student.studyProgram || '-'}</p>
              </div>
            </div>
            
            {(student.parentsName || student.parentsPhone) && (
              <div className="mt-4 pt-4 border-t border-gray-200">
                <h3 className="font-semibold text-gray-900 mb-2">Parent/Guardian Information</h3>
                <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                  {student.parentsName && (
                    <div>
                      <p className="text-sm text-gray-600">Name</p>
                      <p className="text-gray-900">{student.parentsName}</p>
                    </div>
                  )}
                  {student.parentsPhone && (
                    <div>
                      <p className="text-sm text-gray-600">Phone</p>
                      <p className="text-gray-900">{student.parentsPhone}</p>
                    </div>
                  )}
                </div>
              </div>
            )}
          </div>
          
          <Button variant="outline" onClick={() => navigate(`/students/${id}/edit`)}>
            Edit Student
          </Button>
        </div>
      </Card>
      
      {/* Tabs */}
      <Tabs
        tabs={[
          { id: 'overview', label: 'Overview' },
          { id: 'documents', label: 'Documents' },
          { id: 'visits', label: 'Residence & Visits' },
          { id: 'phone', label: 'Slovak Phone Number' },
        ]}
        defaultTab="overview"
      >
        {(activeTab) => (
          <>
            {/* Overview Tab */}
            {activeTab === 'overview' && (
              <div className="space-y-6">
                <Card className="p-6">
                  <h2 className="text-lg font-semibold text-gray-900 mb-4">Stage Progress</h2>
                  <div className="space-y-4">
                    {Object.values(StudentStage).map((stage, index) => {
                      const isCurrent = student.currentStage === stage;
                      const stageIndex = Object.values(StudentStage).indexOf(student.currentStage);
                      const isCompleted = index < stageIndex;
                      
                      return (
                        <div key={stage} className="flex items-center gap-4">
                          <div
                            className={`w-8 h-8 rounded-full flex items-center justify-center ${
                              isCompleted
                                ? 'bg-green-500 text-white'
                                : isCurrent
                                ? 'bg-blue-500 text-white'
                                : 'bg-gray-200 text-gray-500'
                            }`}
                          >
                            {isCompleted ? '✓' : index + 1}
                          </div>
                          <div className="flex-1">
                            <div className={`font-medium ${isCurrent ? 'text-blue-600' : 'text-gray-900'}`}>
                              {stageLabels[stage]}
                            </div>
                          </div>
                          {isCurrent && <Badge variant="info">Current</Badge>}
                          {isCompleted && <Badge variant="success">Completed</Badge>}
                        </div>
                      );
                    })}
                  </div>
                </Card>
                
                <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
                  <Card className="p-6">
                    <h3 className="text-lg font-semibold text-gray-900 mb-4">Quick Stats</h3>
                    <div className="space-y-3">
                      <div className="flex justify-between">
                        <span className="text-gray-600">Total Documents</span>
                        <span className="font-semibold">{documents.length}</span>
                      </div>
                      <div className="flex justify-between">
                        <span className="text-gray-600">Visits Scheduled</span>
                        <span className="font-semibold">{visits.length}</span>
                      </div>
                      <div className="flex justify-between">
                        <span className="text-gray-600">Slovak Phone</span>
                        <span className="font-semibold">{phoneNumber ? '✓ Assigned' : '✗ Not Assigned'}</span>
                      </div>
                    </div>
                  </Card>
                  
                  {student.residence && (
                    <Card className="p-6">
                      <h3 className="text-lg font-semibold text-gray-900 mb-4">Residence</h3>
                      <div className="space-y-2">
                        <div>
                          <span className="text-sm text-gray-600">Address</span>
                          <p className="text-gray-900">{student.residence.address}</p>
                        </div>
                        <div>
                          <span className="text-sm text-gray-600">City</span>
                          <p className="text-gray-900">{student.residence.city}</p>
                        </div>
                        {student.residence.dormName && (
                          <div>
                            <span className="text-sm text-gray-600">Dorm</span>
                            <p className="text-gray-900">{student.residence.dormName}</p>
                          </div>
                        )}
                        {student.residence.validFrom && student.residence.validTo && (
                          <div>
                            <span className="text-sm text-gray-600">Valid Period</span>
                            <p className="text-gray-900">
                              {formatDate(student.residence.validFrom)} - {formatDate(student.residence.validTo)}
                            </p>
                          </div>
                        )}
                      </div>
                    </Card>
                  )}
                </div>
              </div>
            )}
            
            {/* Documents Tab */}
            {activeTab === 'documents' && (
              <div className="space-y-6">
                <div className="flex justify-between items-center">
                  <h2 className="text-lg font-semibold text-gray-900">Documents</h2>
                  <Button onClick={() => navigate(`/students/${id}/documents/new`)}>
                    + Add Document
                  </Button>
                </div>
                
                <Card>
                  <Table
                    data={documents}
                    columns={[
                      {
                        key: 'type',
                        header: 'Document Type',
                        render: (doc) => doc.type.replace(/_/g, ' ').toUpperCase(),
                      },
                      {
                        key: 'status',
                        header: 'Status',
                        render: (doc) => (
                          <Badge variant="info">
                            {doc.status.replace(/_/g, ' ').toUpperCase()}
                          </Badge>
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
                          if (!doc.expiryDate) return '-';
                          const days = getDaysUntil(doc.expiryDate);
                          if (days === null) return '-';
                          
                          let variant: 'success' | 'warning' | 'error' = 'success';
                          if (days < 7) variant = 'error';
                          else if (days < 30) variant = 'warning';
                          
                          return <Badge variant={variant}>{formatDaysLeft(doc.expiryDate)}</Badge>;
                        },
                      },
                    ]}
                    emptyMessage="No documents found"
                  />
                </Card>
              </div>
            )}
            
            {/* Visits Tab */}
            {activeTab === 'visits' && (
              <div className="space-y-6">
                {student.residence && (
                  <Card className="p-6">
                    <h2 className="text-lg font-semibold text-gray-900 mb-4">Residence Information</h2>
                    <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
                      <div>
                        <p className="text-sm text-gray-600">Address</p>
                        <p className="text-gray-900">{student.residence.address}</p>
                      </div>
                      <div>
                        <p className="text-sm text-gray-600">City</p>
                        <p className="text-gray-900">{student.residence.city}</p>
                      </div>
                      {student.residence.dormName && (
                        <div>
                          <p className="text-sm text-gray-600">Dorm Name</p>
                          <p className="text-gray-900">{student.residence.dormName}</p>
                        </div>
                      )}
                      {student.residence.validFrom && student.residence.validTo && (
                        <div>
                          <p className="text-sm text-gray-600">Valid Period</p>
                          <p className="text-gray-900">
                            {formatDate(student.residence.validFrom)} - {formatDate(student.residence.validTo)}
                          </p>
                        </div>
                      )}
                    </div>
                  </Card>
                )}
                
                <div className="flex justify-between items-center">
                  <h2 className="text-lg font-semibold text-gray-900">Police & Medical Visits</h2>
                  <Button onClick={() => navigate(`/students/${id}/visits/new`)}>
                    + Book Visit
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
                        key: 'place',
                        header: 'Place',
                        render: (visit) => visit.place || '-',
                      },
                      {
                        key: 'status',
                        header: 'Status',
                        render: (visit) => (
                          <Badge variant="info">
                            {visit.status.replace(/_/g, ' ').toUpperCase()}
                          </Badge>
                        ),
                      },
                    ]}
                    emptyMessage="No visits scheduled"
                  />
                </Card>
              </div>
            )}
            
            {/* Phone Number Tab */}
            {activeTab === 'phone' && (
              <div className="space-y-6">
                {phoneNumber ? (
                  <Card className="p-6">
                    <div className="flex justify-between items-start mb-6">
                      <h2 className="text-lg font-semibold text-gray-900">Assigned Slovak Phone Number</h2>
                      <Button variant="danger" size="sm">
                        Unassign Phone
                      </Button>
                    </div>
                    
                    <div className="grid grid-cols-1 md:grid-cols-2 gap-6">
                      <div>
                        <p className="text-sm text-gray-600">Phone Number</p>
                        <p className="text-2xl font-bold text-gray-900 mt-1">{phoneNumber.number}</p>
                      </div>
                      <div>
                        <p className="text-sm text-gray-600">Operator</p>
                        <p className="text-gray-900 mt-1">{phoneNumber.operator}</p>
                      </div>
                      <div>
                        <p className="text-sm text-gray-600">Type</p>
                        <p className="text-gray-900 mt-1">{phoneNumber.type.toUpperCase()}</p>
                      </div>
                      <div>
                        <p className="text-sm text-gray-600">Status</p>
                        <Badge variant="info" className="mt-1">
                          {phoneNumber.status.replace(/_/g, ' ').toUpperCase()}
                        </Badge>
                      </div>
                      {phoneNumber.pin && (
                        <div>
                          <p className="text-sm text-gray-600">PIN</p>
                          <p className="text-gray-900 mt-1 font-mono">{phoneNumber.pin}</p>
                        </div>
                      )}
                      {phoneNumber.puk && (
                        <div>
                          <p className="text-sm text-gray-600">PUK</p>
                          <p className="text-gray-900 mt-1 font-mono">{phoneNumber.puk}</p>
                        </div>
                      )}
                      <div>
                        <p className="text-sm text-gray-600">Activated On</p>
                        <p className="text-gray-900 mt-1">{formatDate(phoneNumber.activatedOn)}</p>
                      </div>
                    </div>
                    
                    {phoneNumber.notes && (
                      <div className="mt-6 pt-6 border-t border-gray-200">
                        <p className="text-sm text-gray-600">Notes</p>
                        <p className="text-gray-900 mt-1">{phoneNumber.notes}</p>
                      </div>
                    )}
                  </Card>
                ) : (
                  <Card className="p-6">
                    <h2 className="text-lg font-semibold text-gray-900 mb-4">Assign Slovak Phone Number</h2>
                    <p className="text-gray-600 mb-6">
                      This student doesn't have a Slovak phone number assigned yet. 
                      Select from available phones below.
                    </p>
                    
                    {availablePhones.length > 0 ? (
                      <Table
                        data={availablePhones}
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
                              <Button size="sm">
                                Assign to Student
                              </Button>
                            ),
                          },
                        ]}
                      />
                    ) : (
                      <div className="text-center py-8 text-gray-500">
                        No available phone numbers in stock. Please add new phone numbers in Settings.
                      </div>
                    )}
                  </Card>
                )}
              </div>
            )}
          </>
        )}
      </Tabs>
    </div>
  );
}
