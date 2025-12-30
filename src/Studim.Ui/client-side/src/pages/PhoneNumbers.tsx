import { useState } from 'react';
import { Link } from 'react-router-dom';
import { Card, CardContent } from '../components/ui/card';
import { Button } from '../components/ui/button';
import { Badge } from '../components/ui/badge';
import { Plus, Phone, ArrowRight } from 'lucide-react';
import { phoneNumbers, getPhoneStatusColor, type PhoneStatus } from '../lib/mock-data';

export function PhoneNumbers() {
  const [statusFilter, setStatusFilter] = useState<PhoneStatus | 'all'>('all');

  const filteredPhones = phoneNumbers.filter(phone => 
    statusFilter === 'all' || phone.status === statusFilter
  );

  const statuses: (PhoneStatus | 'all')[] = ['all', 'In stock', 'Assigned', 'Lost', 'Blocked', 'Inactive'];

  const statusCounts = phoneNumbers.reduce((acc, phone) => {
    acc[phone.status] = (acc[phone.status] || 0) + 1;
    return acc;
  }, {} as Record<string, number>);

  return (
    <div className="p-8 space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-neutral-900 mb-1">Slovak Phone Numbers</h1>
          <p className="text-neutral-500">Manage SIM cards and phone numbers inventory</p>
        </div>
        <Button className="bg-blue-600 hover:bg-blue-700">
          <Plus className="w-4 h-4 mr-2" />
          Add Phone Number
        </Button>
      </div>

      {/* Stats */}
      <div className="grid grid-cols-1 md:grid-cols-5 gap-6">
        <Card>
          <CardContent className="p-6">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm text-neutral-600 mb-1">Total</p>
                <p className="text-2xl text-neutral-900">{phoneNumbers.length}</p>
              </div>
              <Phone className="w-8 h-8 text-neutral-400" />
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardContent className="p-6">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm text-neutral-600 mb-1">In Stock</p>
                <p className="text-2xl text-blue-600">{statusCounts['In stock'] || 0}</p>
              </div>
              <Phone className="w-8 h-8 text-blue-500" />
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardContent className="p-6">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm text-neutral-600 mb-1">Assigned</p>
                <p className="text-2xl text-green-600">{statusCounts['Assigned'] || 0}</p>
              </div>
              <Phone className="w-8 h-8 text-green-500" />
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardContent className="p-6">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm text-neutral-600 mb-1">Lost</p>
                <p className="text-2xl text-red-600">{statusCounts['Lost'] || 0}</p>
              </div>
              <Phone className="w-8 h-8 text-red-500" />
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardContent className="p-6">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm text-neutral-600 mb-1">Blocked</p>
                <p className="text-2xl text-orange-600">{statusCounts['Blocked'] || 0}</p>
              </div>
              <Phone className="w-8 h-8 text-orange-500" />
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Filters */}
      <Card>
        <CardContent className="p-6">
          <div className="flex items-center gap-3">
            <p className="text-sm text-neutral-600">Filter by status:</p>
            <div className="flex flex-wrap gap-2">
              {statuses.map((status) => (
                <Button
                  key={status}
                  variant={statusFilter === status ? 'default' : 'outline'}
                  size="sm"
                  onClick={() => setStatusFilter(status)}
                  className={statusFilter === status ? 'bg-blue-600 hover:bg-blue-700' : ''}
                >
                  {status === 'all' ? 'All' : status}
                </Button>
              ))}
            </div>
          </div>
        </CardContent>
      </Card>

      {/* Phone Numbers Table */}
      <Card>
        <CardContent className="p-0">
          <div className="overflow-x-auto">
            <table className="w-full">
              <thead>
                <tr className="border-b border-neutral-200 bg-neutral-50">
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Phone Number</th>
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Status</th>
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Assigned Student</th>
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Operator</th>
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Type</th>
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Activated On</th>
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Notes</th>
                  <th className="text-right py-3 px-6 text-sm text-neutral-600">Actions</th>
                </tr>
              </thead>
              <tbody>
                {filteredPhones.length === 0 ? (
                  <tr>
                    <td colSpan={8} className="py-12 text-center text-neutral-500">
                      <Phone className="w-12 h-12 mx-auto mb-3 text-neutral-300" />
                      <p>No phone numbers found</p>
                    </td>
                  </tr>
                ) : (
                  filteredPhones.map((phone) => (
                    <tr key={phone.id} className="border-b border-neutral-100 hover:bg-neutral-50">
                      <td className="py-4 px-6">
                        <div className="flex items-center gap-2">
                          <Phone className="w-4 h-4 text-neutral-400" />
                          <span className="text-neutral-900 font-mono">{phone.number}</span>
                        </div>
                      </td>
                      <td className="py-4 px-6">
                        <Badge className={getPhoneStatusColor(phone.status)}>
                          {phone.status}
                        </Badge>
                      </td>
                      <td className="py-4 px-6">
                        {phone.studentId && phone.studentName ? (
                          <Link to={`/students/${phone.studentId}`} className="text-blue-600 hover:underline">
                            {phone.studentName}
                          </Link>
                        ) : (
                          <span className="text-neutral-400">Not assigned</span>
                        )}
                      </td>
                      <td className="py-4 px-6 text-neutral-700">{phone.operator}</td>
                      <td className="py-4 px-6 text-neutral-700">{phone.type}</td>
                      <td className="py-4 px-6 text-neutral-700">{phone.activatedOn || '—'}</td>
                      <td className="py-4 px-6 text-sm text-neutral-600">
                        {phone.notes || '—'}
                      </td>
                      <td className="py-4 px-6 text-right">
                        {phone.studentId ? (
                          <Link to={`/students/${phone.studentId}`}>
                            <Button variant="ghost" size="sm">
                              View Student
                              <ArrowRight className="w-4 h-4 ml-2" />
                            </Button>
                          </Link>
                        ) : (
                          <Button variant="ghost" size="sm">
                            Edit
                          </Button>
                        )}
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}
