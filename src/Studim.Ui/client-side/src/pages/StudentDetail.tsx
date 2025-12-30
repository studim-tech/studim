import { useParams, Link } from 'react-router-dom';
import { Card, CardContent, CardHeader, CardTitle } from '../components/ui/card';
import { Button } from '../components/ui/button';
import { Badge } from '../components/ui/badge';
import { Tabs, TabsContent, TabsList, TabsTrigger } from '../components/ui/tabs';
import { ArrowLeft, Mail, Phone as PhoneIcon, User, MapPin, GraduationCap, Edit, Plus, AlertCircle, Calendar, FileText } from 'lucide-react';
import { students, documents, visits, phoneNumbers, payments, getStageColor, getDaysUntilExpiry, getExpiryColor, getDocumentStatusColor, getVisitStatusColor, getPhoneStatusColor, type StudentStage } from '../lib/mock-data';
import { Avatar, AvatarFallback } from '../components/ui/avatar';

export function StudentDetail() {
  const { id } from useParams<{ id: string }>();
  const student = students.find(s => s.id === id);
  
  if (!student) {
    return (
      <div className="p-8">
        <div className="text-center py-12">
          <p className="text-neutral-500">Student not found</p>
          <Link to="/students">
            <Button className="mt-4">Back to Students</Button>
          </Link>
        </div>
      </div>
    );
  }

  const studentDocs = documents.filter(d => d.studentId === id);
  const studentVisits = visits.filter(v => v.studentId === id);
  const studentPhone = phoneNumbers.find(p => p.studentId === id);
  const studentPayments = payments.filter(p => p.studentId === id);

  const expiringDocs = studentDocs.filter(doc => {
    const days = getDaysUntilExpiry(doc.expiryDate);
    return days >= 0 && days <= 30;
  });

  const nextVisit = studentVisits
    .filter(v => new Date(v.dateTime) > new Date())
    .sort((a, b) => new Date(a.dateTime).getTime() - new Date(b.dateTime).getTime())[0];

  const stages: StudentStage[] = [
    'ЗАЯВА',
    'ЗАРАХУВАННЯ',
    'ПЕРЕЇЗД',
    'ЛЕГАЛІЗАЦІЯ',
    'АРХІВ',
  ];

  const currentStageIndex = stages.indexOf(student.stage);

  return (
    <div className="p-8 space-y-6">
      {/* Back Button */}
      <Link to="/students">
        <Button variant="ghost" size="sm">
          <ArrowLeft className="w-4 h-4 mr-2" />
          Back to Students
        </Button>
      </Link>

      {/* Header Card */}
      <Card>
        <CardContent className="p-6">
          <div className="flex items-start justify-between">
            <div className="flex items-start gap-4">
              <Avatar className="w-16 h-16">
                <AvatarFallback className="bg-blue-100 text-blue-600 text-xl">
                  {student.name.split(' ').map(n => n[0]).join('')}
                </AvatarFallback>
              </Avatar>
              <div className="space-y-3">
                <div>
                  <h1 className="text-neutral-900 mb-1">{student.name}</h1>
                  <Badge className={`${getStageColor(student.stage)} text-sm`}>
                    {student.stage}
                  </Badge>
                </div>
                
                <div className="grid grid-cols-1 md:grid-cols-2 gap-x-8 gap-y-2 text-sm">
                  <div className="flex items-center gap-2 text-neutral-600">
                    <Mail className="w-4 h-4" />
                    <span>{student.email}</span>
                  </div>
                  <div className="flex items-center gap-2 text-neutral-600">
                    <PhoneIcon className="w-4 h-4" />
                    <span>{student.phone}</span>
                  </div>
                  <div className="flex items-center gap-2 text-neutral-600">
                    <User className="w-4 h-4" />
                    <span>Parent: {student.parentName} ({student.parentPhone})</span>
                  </div>
                  <div className="flex items-center gap-2 text-neutral-600">
                    <MapPin className="w-4 h-4" />
                    <span>{student.city}</span>
                  </div>
                  <div className="flex items-center gap-2 text-neutral-600">
                    <GraduationCap className="w-4 h-4" />
                    <span>{student.university}</span>
                  </div>
                  <div className="flex items-center gap-2 text-neutral-600">
                    <User className="w-4 h-4" />
                    <span>Curator: {student.curator}</span>
                  </div>
                </div>
              </div>
            </div>
            
            <div className="flex gap-2">
              <Button variant="outline" size="sm">
                <Edit className="w-4 h-4 mr-2" />
                Edit
              </Button>
            </div>
          </div>
        </CardContent>
      </Card>

      {/* Tabs */}
      <Tabs defaultValue="overview" className="space-y-6">
        <TabsList className="bg-white border border-neutral-200">
          <TabsTrigger value="overview">Overview</TabsTrigger>
          <TabsTrigger value="documents">Documents</TabsTrigger>
          <TabsTrigger value="visits">Residence & Visits</TabsTrigger>
          <TabsTrigger value="phone">Slovak Phone</TabsTrigger>
          <TabsTrigger value="payments">Payments</TabsTrigger>
        </TabsList>

        {/* Overview Tab */}
        <TabsContent value="overview" className="space-y-6">
          {/* Progress Stepper */}
          <Card>
            <CardHeader>
              <CardTitle>Enrollment Progress</CardTitle>
            </CardHeader>
            <CardContent>
              <div className="relative">
                <div className="flex justify-between items-start">
                  {stages.map((stage, index) => {
                    const isCompleted = index < currentStageIndex;
                    const isCurrent = index === currentStageIndex;
                    
                    return (
                      <div key={stage} className="flex-1 relative">
                        <div className="flex flex-col items-center">
                          <div className={`
                            w-10 h-10 rounded-full flex items-center justify-center mb-2
                            ${isCompleted ? 'bg-green-500 text-white' : isCurrent ? 'bg-blue-500 text-white' : 'bg-neutral-200 text-neutral-500'}
                          `}>
                            {isCompleted ? '✓' : index + 1}
                          </div>
                          <p className="text-xs text-center text-neutral-600 max-w-[100px]">{stage}</p>
                        </div>
                        {index < stages.length - 1 && (
                          <div className={`
                            absolute top-5 left-1/2 w-full h-0.5
                            ${isCompleted ? 'bg-green-500' : 'bg-neutral-200'}
                          `} />
                        )}
                      </div>
                    );
                  })}
                </div>
              </div>
            </CardContent>
          </Card>

          {/* Quick Info Cards */}
          <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
            <Card>
              <CardHeader className="pb-3">
                <CardTitle className="text-sm flex items-center gap-2">
                  <FileText className="w-4 h-4 text-orange-500" />
                  Expiring Documents
                </CardTitle>
              </CardHeader>
              <CardContent>
                {expiringDocs.length === 0 ? (
                  <p className="text-neutral-500">No documents expiring soon</p>
                ) : (
                  <div className="space-y-2">
                    {expiringDocs.map(doc => {
                      const days = getDaysUntilExpiry(doc.expiryDate);
                      return (
                        <div key={doc.id} className="flex items-center justify-between text-sm">
                          <span className="text-neutral-700">{doc.type}</span>
                          <span className={getExpiryColor(days)}>{days} days</span>
                        </div>
                      );
                    })}
                  </div>
                )}
              </CardContent>
            </Card>

            <Card>
              <CardHeader className="pb-3">
                <CardTitle className="text-sm flex items-center gap-2">
                  <Calendar className="w-4 h-4 text-blue-500" />
                  Next Visit
                </CardTitle>
              </CardHeader>
              <CardContent>
                {nextVisit ? (
                  <div className="space-y-1">
                    <p className="text-neutral-900">{nextVisit.dateTime}</p>
                    <p className="text-sm text-neutral-600">{nextVisit.type} - {nextVisit.city}</p>
                    <Badge className="bg-blue-100 text-blue-700 mt-2">{nextVisit.status}</Badge>
                  </div>
                ) : (
                  <p className="text-neutral-500">No upcoming visits</p>
                )}
              </CardContent>
            </Card>

            <Card>
              <CardHeader className="pb-3">
                <CardTitle className="text-sm flex items-center gap-2">
                  <PhoneIcon className="w-4 h-4 text-green-500" />
                  Slovak Phone
                </CardTitle>
              </CardHeader>
              <CardContent>
                {studentPhone ? (
                  <div className="space-y-1">
                    <p className="text-neutral-900">{studentPhone.number}</p>
                    <p className="text-sm text-neutral-600">{studentPhone.operator}</p>
                    <Badge className={`${getPhoneStatusColor(studentPhone.status)} mt-2`}>
                      {studentPhone.status}
                    </Badge>
                  </div>
                ) : (
                  <div>
                    <p className="text-neutral-500 mb-3">No phone assigned</p>
                    <Button size="sm" variant="outline">
                      <Plus className="w-4 h-4 mr-2" />
                      Assign Phone
                    </Button>
                  </div>
                )}
              </CardContent>
            </Card>
          </div>
        </TabsContent>

        {/* Documents Tab */}
        <TabsContent value="documents">
          <Card>
            <CardHeader className="flex flex-row items-center justify-between">
              <CardTitle>Documents</CardTitle>
              <Button size="sm">
                <Plus className="w-4 h-4 mr-2" />
                Add Document
              </Button>
            </CardHeader>
            <CardContent>
              {studentDocs.length === 0 ? (
                <div className="text-center py-8 text-neutral-500">
                  <FileText className="w-12 h-12 mx-auto mb-3 text-neutral-300" />
                  <p>No documents yet</p>
                </div>
              ) : (
                <div className="overflow-x-auto">
                  <table className="w-full">
                    <thead>
                      <tr className="border-b border-neutral-200">
                        <th className="text-left py-3 px-4 text-sm text-neutral-600">Document Type</th>
                        <th className="text-left py-3 px-4 text-sm text-neutral-600">Status</th>
                        <th className="text-left py-3 px-4 text-sm text-neutral-600">Issue Date</th>
                        <th className="text-left py-3 px-4 text-sm text-neutral-600">Expiry Date</th>
                        <th className="text-left py-3 px-4 text-sm text-neutral-600">Days Left</th>
                        <th className="text-left py-3 px-4 text-sm text-neutral-600">Notes</th>
                      </tr>
                    </thead>
                    <tbody>
                      {studentDocs.map((doc) => {
                        const daysLeft = getDaysUntilExpiry(doc.expiryDate);
                        return (
                          <tr key={doc.id} className="border-b border-neutral-100 hover:bg-neutral-50">
                            <td className="py-3 px-4 text-neutral-900">{doc.type}</td>
                            <td className="py-3 px-4">
                              <Badge className={getDocumentStatusColor(doc.status)}>
                                {doc.status}
                              </Badge>
                            </td>
                            <td className="py-3 px-4 text-neutral-700">{doc.issueDate}</td>
                            <td className="py-3 px-4 text-neutral-700">{doc.expiryDate}</td>
                            <td className="py-3 px-4">
                              <span className={`flex items-center gap-1 ${getExpiryColor(daysLeft)}`}>
                                {daysLeft <= 7 && <AlertCircle className="w-4 h-4" />}
                                {daysLeft > 0 ? `${daysLeft} days` : daysLeft === 0 ? 'Today' : 'Expired'}
                              </span>
                            </td>
                            <td className="py-3 px-4 text-sm text-neutral-600">{doc.notes || '—'}</td>
                          </tr>
                        );
                      })}
                    </tbody>
                  </table>
                </div>
              )}
            </CardContent>
          </Card>
        </TabsContent>

        {/* Visits Tab */}
        <TabsContent value="visits" className="space-y-6">
          <Card>
            <CardHeader>
              <CardTitle>Residence Information</CardTitle>
            </CardHeader>
            <CardContent>
              <div className="grid grid-cols-2 gap-4">
                <div>
                  <p className="text-sm text-neutral-600 mb-1">City</p>
                  <p className="text-neutral-900">{student.city}</p>
                </div>
                <div>
                  <p className="text-sm text-neutral-600 mb-1">University</p>
                  <p className="text-neutral-900">{student.university}</p>
                </div>
              </div>
            </CardContent>
          </Card>

          <Card>
            <CardHeader className="flex flex-row items-center justify-between">
              <CardTitle>Police Visits</CardTitle>
              <Button size="sm">
                <Plus className="w-4 h-4 mr-2" />
                Add Visit
              </Button>
            </CardHeader>
            <CardContent>
              {studentVisits.filter(v => v.type === 'Police').length === 0 ? (
                <div className="text-center py-8 text-neutral-500">
                  <Calendar className="w-12 h-12 mx-auto mb-3 text-neutral-300" />
                  <p>No police visits recorded</p>
                </div>
              ) : (
                <div className="overflow-x-auto">
                  <table className="w-full">
                    <thead>
                      <tr className="border-b border-neutral-200">
                        <th className="text-left py-3 px-4 text-sm text-neutral-600">Date & Time</th>
                        <th className="text-left py-3 px-4 text-sm text-neutral-600">City</th>
                        <th className="text-left py-3 px-4 text-sm text-neutral-600">PIN Code</th>
                        <th className="text-left py-3 px-4 text-sm text-neutral-600">Status</th>
                        <th className="text-left py-3 px-4 text-sm text-neutral-600">Notes</th>
                      </tr>
                    </thead>
                    <tbody>
                      {studentVisits.filter(v => v.type === 'Police').map((visit) => (
                        <tr key={visit.id} className="border-b border-neutral-100 hover:bg-neutral-50">
                          <td className="py-3 px-4 text-neutral-900">{visit.dateTime}</td>
                          <td className="py-3 px-4 text-neutral-700">{visit.city}</td>
                          <td className="py-3 px-4 text-neutral-700">{visit.pinCode || '—'}</td>
                          <td className="py-3 px-4">
                            <Badge className={getVisitStatusColor(visit.status)}>
                              {visit.status}
                            </Badge>
                          </td>
                          <td className="py-3 px-4 text-sm text-neutral-600">{visit.notes || '—'}</td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              )}
            </CardContent>
          </Card>

          <Card>
            <CardHeader className="flex flex-row items-center justify-between">
              <CardTitle>Medical Checks</CardTitle>
              <Button size="sm">
                <Plus className="w-4 h-4 mr-2" />
                Add Check
              </Button>
            </CardHeader>
            <CardContent>
              {studentVisits.filter(v => v.type === 'Medical').length === 0 ? (
                <div className="text-center py-8 text-neutral-500">
                  <Calendar className="w-12 h-12 mx-auto mb-3 text-neutral-300" />
                  <p>No medical checks recorded</p>
                </div>
              ) : (
                <div className="overflow-x-auto">
                  <table className="w-full">
                    <thead>
                      <tr className="border-b border-neutral-200">
                        <th className="text-left py-3 px-4 text-sm text-neutral-600">Date & Time</th>
                        <th className="text-left py-3 px-4 text-sm text-neutral-600">Place</th>
                        <th className="text-left py-3 px-4 text-sm text-neutral-600">Status</th>
                        <th className="text-left py-3 px-4 text-sm text-neutral-600">Notes</th>
                      </tr>
                    </thead>
                    <tbody>
                      {studentVisits.filter(v => v.type === 'Medical').map((visit) => (
                        <tr key={visit.id} className="border-b border-neutral-100 hover:bg-neutral-50">
                          <td className="py-3 px-4 text-neutral-900">{visit.dateTime}</td>
                          <td className="py-3 px-4 text-neutral-700">{visit.city}</td>
                          <td className="py-3 px-4">
                            <Badge className={getVisitStatusColor(visit.status)}>
                              {visit.status}
                            </Badge>
                          </td>
                          <td className="py-3 px-4 text-sm text-neutral-600">{visit.notes || '—'}</td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              )}
            </CardContent>
          </Card>
        </TabsContent>

        {/* Phone Tab */}
        <TabsContent value="phone">
          <Card>
            <CardHeader>
              <CardTitle>Slovak Phone Number</CardTitle>
            </CardHeader>
            <CardContent>
              {studentPhone ? (
                <div className="space-y-4">
                  <div className="grid grid-cols-2 gap-6">
                    <div>
                      <p className="text-sm text-neutral-600 mb-1">Phone Number</p>
                      <p className="text-neutral-900">{studentPhone.number}</p>
                    </div>
                    <div>
                      <p className="text-sm text-neutral-600 mb-1">Operator</p>
                      <p className="text-neutral-900">{studentPhone.operator}</p>
                    </div>
                    <div>
                      <p className="text-sm text-neutral-600 mb-1">Type</p>
                      <p className="text-neutral-900">{studentPhone.type}</p>
                    </div>
                    <div>
                      <p className="text-sm text-neutral-600 mb-1">Status</p>
                      <Badge className={getPhoneStatusColor(studentPhone.status)}>
                        {studentPhone.status}
                      </Badge>
                    </div>
                    {studentPhone.activatedOn && (
                      <div>
                        <p className="text-sm text-neutral-600 mb-1">Activated On</p>
                        <p className="text-neutral-900">{studentPhone.activatedOn}</p>
                      </div>
                    )}
                    {studentPhone.deactivatedOn && (
                      <div>
                        <p className="text-sm text-neutral-600 mb-1">Deactivated On</p>
                        <p className="text-neutral-900">{studentPhone.deactivatedOn}</p>
                      </div>
                    )}
                    <div>
                      <p className="text-sm text-neutral-600 mb-1">PIN</p>
                      <p className="text-neutral-900 font-mono">••••</p>
                    </div>
                    <div>
                      <p className="text-sm text-neutral-600 mb-1">PUK</p>
                      <p className="text-neutral-900 font-mono">••••••••</p>
                    </div>
                  </div>
                  {studentPhone.notes && (
                    <div>
                      <p className="text-sm text-neutral-600 mb-1">Notes</p>
                      <p className="text-neutral-700">{studentPhone.notes}</p>
                    </div>
                  )}
                </div>
              ) : (
                <div className="text-center py-12">
                  <PhoneIcon className="w-12 h-12 mx-auto mb-3 text-neutral-300" />
                  <p className="text-neutral-500 mb-4">No phone number assigned to this student</p>
                  <Button>
                    <Plus className="w-4 h-4 mr-2" />
                    Assign Phone Number
                  </Button>
                </div>
              )}
            </CardContent>
          </Card>
        </TabsContent>

        {/* Payments Tab */}
        <TabsContent value="payments">
          <Card>
            <CardHeader className="flex flex-row items-center justify-between">
              <CardTitle>Payments</CardTitle>
              <Button size="sm">
                <Plus className="w-4 h-4 mr-2" />
                Add Payment
              </Button>
            </CardHeader>
            <CardContent>
              {studentPayments.length === 0 ? (
                <div className="text-center py-8 text-neutral-500">
                  <FileText className="w-12 h-12 mx-auto mb-3 text-neutral-300" />
                  <p>No payments recorded</p>
                </div>
              ) : (
                <div className="overflow-x-auto">
                  <table className="w-full">
                    <thead>
                      <tr className="border-b border-neutral-200">
                        <th className="text-left py-3 px-4 text-sm text-neutral-600">Service</th>
                        <th className="text-left py-3 px-4 text-sm text-neutral-600">Amount</th>
                        <th className="text-left py-3 px-4 text-sm text-neutral-600">Status</th>
                        <th className="text-left py-3 px-4 text-sm text-neutral-600">Paid On</th>
                        <th className="text-left py-3 px-4 text-sm text-neutral-600">Notes</th>
                      </tr>
                    </thead>
                    <tbody>
                      {studentPayments.map((payment) => (
                        <tr key={payment.id} className="border-b border-neutral-100 hover:bg-neutral-50">
                          <td className="py-3 px-4 text-neutral-900">{payment.service}</td>
                          <td className="py-3 px-4 text-neutral-900">€{payment.amount}</td>
                          <td className="py-3 px-4">
                            <Badge className={
                              payment.status === 'Paid' ? 'bg-green-100 text-green-700' :
                              payment.status === 'Partially paid' ? 'bg-yellow-100 text-yellow-700' :
                              payment.status === 'Debt' ? 'bg-red-100 text-red-700' :
                              'bg-neutral-100 text-neutral-700'
                            }>
                              {payment.status}
                            </Badge>
                          </td>
                          <td className="py-3 px-4 text-neutral-700">{payment.paidOn || '—'}</td>
                          <td className="py-3 px-4 text-sm text-neutral-600">{payment.notes || '—'}</td>
                        </tr>
                      ))}
                    </tbody>
                  </table>
                </div>
              )}
            </CardContent>
          </Card>
        </TabsContent>
      </Tabs>
    </div>
  );
}