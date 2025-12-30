import { Card, CardContent, CardHeader, CardTitle } from '../components/ui/card';
import { Badge } from '../components/ui/badge';
import { Button } from '../components/ui/button';
import { Users, FileText, Calendar, Phone, ArrowRight, AlertCircle } from 'lucide-react';
import { PieChart, Pie, Cell, ResponsiveContainer, Legend, Tooltip } from 'recharts';
import { students, documents, visits, phoneNumbers, getDaysUntilExpiry, getExpiryColor, getStageColor } from '../lib/mock-data';
import { Link } from 'react-router-dom';

export function Dashboard() {
  // Calculate stats
  const totalStudents = students.length;
  
  const stageStats = students.reduce((acc, student) => {
    acc[student.stage] = (acc[student.stage] || 0) + 1;
    return acc;
  }, {} as Record<string, number>);

  const expiringDocs = documents.filter(doc => {
    const days = getDaysUntilExpiry(doc.expiryDate);
    return days >= 0 && days <= 30;
  });

  const upcomingVisits = visits.filter(visit => {
    const visitDate = new Date(visit.dateTime);
    const today = new Date();
    const nextWeek = new Date(today.getTime() + 7 * 24 * 60 * 60 * 1000);
    return visitDate >= today && visitDate <= nextWeek;
  });

  const phoneStats = phoneNumbers.reduce((acc, phone) => {
    acc[phone.status] = (acc[phone.status] || 0) + 1;
    return acc;
  }, {} as Record<string, number>);

  // Chart data
  const chartData = Object.entries(stageStats).map(([stage, count]) => ({
    name: stage,
    value: count,
  }));

  const COLORS = ['#94a3b8', '#fbbf24', '#3b82f6', '#a855f7', '#f97316', '#22c55e'];

  return (
    <div className="p-8 space-y-8">
      <div>
        <h1 className="text-neutral-900 mb-1">Dashboard</h1>
        <p className="text-neutral-500">Overview of your agency operations</p>
      </div>

      {/* Top Stats */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm text-neutral-600">Total Students</CardTitle>
            <Users className="w-4 h-4 text-neutral-400" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl text-neutral-900">{totalStudents}</div>
            <p className="text-xs text-neutral-500 mt-1">Active enrollments</p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm text-neutral-600">Expiring Documents</CardTitle>
            <FileText className="w-4 h-4 text-orange-500" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl text-orange-600">{expiringDocs.length}</div>
            <p className="text-xs text-neutral-500 mt-1">Within 30 days</p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm text-neutral-600">Upcoming Visits</CardTitle>
            <Calendar className="w-4 h-4 text-blue-500" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl text-blue-600">{upcomingVisits.length}</div>
            <p className="text-xs text-neutral-500 mt-1">This week</p>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex flex-row items-center justify-between pb-2">
            <CardTitle className="text-sm text-neutral-600">Phone Numbers</CardTitle>
            <Phone className="w-4 h-4 text-green-500" />
          </CardHeader>
          <CardContent>
            <div className="text-2xl text-green-600">{phoneStats['Assigned'] || 0}</div>
            <p className="text-xs text-neutral-500 mt-1">{phoneStats['In stock'] || 0} available in stock</p>
          </CardContent>
        </Card>
      </div>

      {/* Charts and Tables Row */}
      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {/* Students by Stage Chart */}
        <Card>
          <CardHeader>
            <CardTitle>Students by Stage</CardTitle>
          </CardHeader>
          <CardContent>
            <ResponsiveContainer width="100%" height={300}>
              <PieChart>
                <Pie
                  data={chartData}
                  cx="50%"
                  cy="50%"
                  labelLine={false}
                  label={({ name, value }) => `${value}`}
                  outerRadius={80}
                  fill="#8884d8"
                  dataKey="value"
                >
                  {chartData.map((entry, index) => (
                    <Cell key={`cell-${index}`} fill={COLORS[index % COLORS.length]} />
                  ))}
                </Pie>
                <Tooltip />
                <Legend />
              </PieChart>
            </ResponsiveContainer>
          </CardContent>
        </Card>

        {/* Phone Numbers Widget */}
        <Card>
          <CardHeader>
            <CardTitle>Slovak Phone Numbers</CardTitle>
          </CardHeader>
          <CardContent>
            <div className="space-y-4">
              <div className="grid grid-cols-2 gap-4">
                <div className="bg-green-50 rounded-lg p-4">
                  <div className="text-2xl text-green-700">{phoneStats['Assigned'] || 0}</div>
                  <p className="text-sm text-green-600 mt-1">Assigned</p>
                </div>
                <div className="bg-blue-50 rounded-lg p-4">
                  <div className="text-2xl text-blue-700">{phoneStats['In stock'] || 0}</div>
                  <p className="text-sm text-blue-600 mt-1">In Stock</p>
                </div>
                <div className="bg-red-50 rounded-lg p-4">
                  <div className="text-2xl text-red-700">{phoneStats['Lost'] || 0}</div>
                  <p className="text-sm text-red-600 mt-1">Lost</p>
                </div>
                <div className="bg-orange-50 rounded-lg p-4">
                  <div className="text-2xl text-orange-700">{phoneStats['Blocked'] || 0}</div>
                  <p className="text-sm text-orange-600 mt-1">Blocked</p>
                </div>
              </div>
              <Link to="/phone-numbers">
                <Button variant="outline" className="w-full">
                  View All Phone Numbers
                  <ArrowRight className="w-4 h-4 ml-2" />
                </Button>
              </Link>
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Documents Expiring Soon */}
      <Card>
        <CardHeader className="flex flex-row items-center justify-between">
          <div>
            <CardTitle>Documents Expiring Soon</CardTitle>
            <p className="text-sm text-neutral-500 mt-1">Documents expiring within 30 days</p>
          </div>
          <Link to="/documents">
            <Button variant="outline" size="sm">
              View All
              <ArrowRight className="w-4 h-4 ml-2" />
            </Button>
          </Link>
        </CardHeader>
        <CardContent>
          {expiringDocs.length === 0 ? (
            <div className="text-center py-8 text-neutral-500">
              <FileText className="w-12 h-12 mx-auto mb-3 text-neutral-300" />
              <p>No documents expiring soon</p>
            </div>
          ) : (
            <div className="overflow-x-auto">
              <table className="w-full">
                <thead>
                  <tr className="border-b border-neutral-200">
                    <th className="text-left py-3 px-4 text-sm text-neutral-600">Student</th>
                    <th className="text-left py-3 px-4 text-sm text-neutral-600">Document Type</th>
                    <th className="text-left py-3 px-4 text-sm text-neutral-600">Expires On</th>
                    <th className="text-left py-3 px-4 text-sm text-neutral-600">Days Left</th>
                    <th className="text-left py-3 px-4 text-sm text-neutral-600">Curator</th>
                    <th className="text-left py-3 px-4 text-sm text-neutral-600"></th>
                  </tr>
                </thead>
                <tbody>
                  {expiringDocs.map((doc) => {
                    const daysLeft = getDaysUntilExpiry(doc.expiryDate);
                    return (
                      <tr key={doc.id} className="border-b border-neutral-100 hover:bg-neutral-50">
                        <td className="py-3 px-4">
                          <Link to={`/students/${doc.studentId}`} className="text-blue-600 hover:underline">
                            {doc.studentName}
                          </Link>
                        </td>
                        <td className="py-3 px-4 text-neutral-700">{doc.type}</td>
                        <td className="py-3 px-4 text-neutral-700">{doc.expiryDate}</td>
                        <td className="py-3 px-4">
                          <span className={`flex items-center gap-1 ${getExpiryColor(daysLeft)}`}>
                            {daysLeft <= 7 && <AlertCircle className="w-4 h-4" />}
                            {daysLeft} days
                          </span>
                        </td>
                        <td className="py-3 px-4 text-neutral-700">{doc.curator}</td>
                        <td className="py-3 px-4">
                          <Link to={`/students/${doc.studentId}`}>
                            <Button variant="ghost" size="sm">View</Button>
                          </Link>
                        </td>
                      </tr>
                    );
                  })}
                </tbody>
              </table>
            </div>
          )}
        </CardContent>
      </Card>

      {/* Upcoming Visits */}
      <Card>
        <CardHeader className="flex flex-row items-center justify-between">
          <div>
            <CardTitle>Upcoming Visits</CardTitle>
            <p className="text-sm text-neutral-500 mt-1">Police and medical visits this week</p>
          </div>
          <Link to="/visits">
            <Button variant="outline" size="sm">
              View All
              <ArrowRight className="w-4 h-4 ml-2" />
            </Button>
          </Link>
        </CardHeader>
        <CardContent>
          {upcomingVisits.length === 0 ? (
            <div className="text-center py-8 text-neutral-500">
              <Calendar className="w-12 h-12 mx-auto mb-3 text-neutral-300" />
              <p>No upcoming visits this week</p>
            </div>
          ) : (
            <div className="overflow-x-auto">
              <table className="w-full">
                <thead>
                  <tr className="border-b border-neutral-200">
                    <th className="text-left py-3 px-4 text-sm text-neutral-600">Date & Time</th>
                    <th className="text-left py-3 px-4 text-sm text-neutral-600">Type</th>
                    <th className="text-left py-3 px-4 text-sm text-neutral-600">City</th>
                    <th className="text-left py-3 px-4 text-sm text-neutral-600">Student</th>
                    <th className="text-left py-3 px-4 text-sm text-neutral-600">Curator</th>
                    <th className="text-left py-3 px-4 text-sm text-neutral-600">Status</th>
                  </tr>
                </thead>
                <tbody>
                  {upcomingVisits.map((visit) => (
                    <tr key={visit.id} className="border-b border-neutral-100 hover:bg-neutral-50">
                      <td className="py-3 px-4 text-neutral-700">{visit.dateTime}</td>
                      <td className="py-3 px-4">
                        <Badge variant="outline" className={visit.type === 'Police' ? 'bg-blue-50 text-blue-700 border-blue-200' : 'bg-purple-50 text-purple-700 border-purple-200'}>
                          {visit.type}
                        </Badge>
                      </td>
                      <td className="py-3 px-4 text-neutral-700">{visit.city}</td>
                      <td className="py-3 px-4">
                        <Link to={`/students/${visit.studentId}`} className="text-blue-600 hover:underline">
                          {visit.studentName}
                        </Link>
                      </td>
                      <td className="py-3 px-4 text-neutral-700">{visit.curator}</td>
                      <td className="py-3 px-4">
                        <Badge variant="secondary" className="bg-blue-100 text-blue-700">
                          {visit.status}
                        </Badge>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </CardContent>
      </Card>
    </div>
  );
}
