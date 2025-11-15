import { useState, useMemo } from 'react';
import { usePhoneNumbersStore } from '../store/phoneNumbersStore';
import { useStudentsStore } from '../store/studentsStore';
import Card from '../components/ui/Card';
import Badge from '../components/ui/Badge';
import { Table } from '../components/ui/Table';
import { Select } from '../components/ui/Select';
import Button from '../components/ui/Button';
import { Tabs } from '../components/ui/Tabs';
import { formatDate } from '../utils/dateHelpers';
import { PhoneStatus } from '../types';

export default function Settings() {
  const students = useStudentsStore((state) => state.students);
  const phoneNumbers = usePhoneNumbersStore((state) => state.phoneNumbers);
  
  const [statusFilter, setStatusFilter] = useState('all');
  
  // Filter phone numbers
  const filteredPhones = useMemo(() => {
    return phoneNumbers.filter(phone => {
      return statusFilter === 'all' || phone.status === statusFilter;
    }).sort((a, b) => {
      // Sort by status priority: IN_STOCK > ASSIGNED > others
      const priority = { in_stock: 0, assigned: 1, lost: 2, blocked: 3, inactive: 4 };
      return (priority[a.status as keyof typeof priority] || 5) - (priority[b.status as keyof typeof priority] || 5);
    });
  }, [phoneNumbers, statusFilter]);
  
  const getStatusVariant = (status: PhoneStatus): 'success' | 'warning' | 'error' | 'info' | 'neutral' => {
    switch (status) {
      case PhoneStatus.IN_STOCK:
        return 'success';
      case PhoneStatus.ASSIGNED:
        return 'info';
      case PhoneStatus.LOST:
      case PhoneStatus.BLOCKED:
        return 'error';
      case PhoneStatus.INACTIVE:
        return 'neutral';
      default:
        return 'neutral';
    }
  };
  
  const stats = {
    total: phoneNumbers.length,
    inStock: phoneNumbers.filter(p => p.status === PhoneStatus.IN_STOCK).length,
    assigned: phoneNumbers.filter(p => p.status === PhoneStatus.ASSIGNED).length,
    lost: phoneNumbers.filter(p => p.status === PhoneStatus.LOST).length,
    blocked: phoneNumbers.filter(p => p.status === PhoneStatus.BLOCKED).length,
  };
  
  return (
    <div className="space-y-6">
      <div>
        <h1 className="text-2xl font-bold text-gray-900">Settings</h1>
        <p className="text-gray-600 mt-1">Manage system settings and phone number registry</p>
      </div>

      <Tabs
        tabs={[
          { id: 'phones', label: 'Phone Numbers Registry' },
          { id: 'general', label: 'General Settings' },
          { id: 'users', label: 'Users & Permissions' },
        ]}
        defaultTab="phones"
      >
        {(activeTab) => (
          <>
            {activeTab === 'phones' && (
              <div className="space-y-6">
                {/* Stats Cards */}
                <div className="grid grid-cols-1 md:grid-cols-5 gap-4">
                  <Card className="p-4">
                    <div className="text-sm text-gray-600">Total Phones</div>
                    <div className="text-2xl font-bold text-gray-900 mt-1">{stats.total}</div>
                  </Card>
                  <Card className="p-4">
                    <div className="text-sm text-gray-600">In Stock</div>
                    <div className="text-2xl font-bold text-green-600 mt-1">{stats.inStock}</div>
                  </Card>
                  <Card className="p-4">
                    <div className="text-sm text-gray-600">Assigned</div>
                    <div className="text-2xl font-bold text-blue-600 mt-1">{stats.assigned}</div>
                  </Card>
                  <Card className="p-4">
                    <div className="text-sm text-gray-600">Lost</div>
                    <div className="text-2xl font-bold text-red-600 mt-1">{stats.lost}</div>
                  </Card>
                  <Card className="p-4">
                    <div className="text-sm text-gray-600">Blocked</div>
                    <div className="text-2xl font-bold text-orange-600 mt-1">{stats.blocked}</div>
                  </Card>
                </div>

                {/* Filters */}
                <Card className="p-6">
                  <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                    <Select
                      label="Status"
                      value={statusFilter}
                      onChange={(e) => setStatusFilter(e.target.value)}
                      options={[
                        { value: 'all', label: 'All Statuses' },
                        { value: PhoneStatus.IN_STOCK, label: 'In Stock' },
                        { value: PhoneStatus.ASSIGNED, label: 'Assigned' },
                        { value: PhoneStatus.LOST, label: 'Lost' },
                        { value: PhoneStatus.BLOCKED, label: 'Blocked' },
                        { value: PhoneStatus.INACTIVE, label: 'Inactive' },
                      ]}
                    />
                    <div className="flex items-end">
                      <Button variant="outline" onClick={() => setStatusFilter('all')}>
                        Reset Filter
                      </Button>
                    </div>
                    <div className="flex items-end justify-end">
                      <Button>+ Add Phone Number</Button>
                    </div>
                  </div>
                </Card>

                {/* Phone Numbers Table */}
                <Card>
                  <Table
                    data={filteredPhones}
                    columns={[
                      {
                        key: 'number',
                        header: 'Phone Number',
                        render: (phone) => (
                          <div className="font-medium text-gray-900">{phone.number}</div>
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
                        key: 'status',
                        header: 'Status',
                        render: (phone) => (
                          <Badge variant={getStatusVariant(phone.status)}>
                            {phone.status.replace(/_/g, ' ').toUpperCase()}
                          </Badge>
                        ),
                      },
                      {
                        key: 'studentId',
                        header: 'Assigned To',
                        render: (phone) => {
                          if (!phone.studentId) return '-';
                          const student = students.find(s => s.id === phone.studentId);
                          return student ? (
                            <div>
                              <div className="font-medium text-gray-900">
                                {student.firstName} {student.lastName}
                              </div>
                              <div className="text-sm text-gray-500">{student.email}</div>
                            </div>
                          ) : '-';
                        },
                      },
                      {
                        key: 'activatedOn',
                        header: 'Activated',
                        render: (phone) => formatDate(phone.activatedOn),
                      },
                      {
                        key: 'pin',
                        header: 'PIN/PUK',
                        render: (phone) => (
                          <div className="text-sm">
                            {phone.pin && <div>PIN: {phone.pin}</div>}
                            {phone.puk && <div>PUK: {phone.puk}</div>}
                            {!phone.pin && !phone.puk && '-'}
                          </div>
                        ),
                      },
                      {
                        key: 'actions',
                        header: 'Actions',
                        render: () => (
                          <div className="flex gap-2">
                            <Button variant="outline" size="sm">
                              Edit
                            </Button>
                          </div>
                        ),
                      },
                    ]}
                    emptyMessage="No phone numbers found"
                  />
                </Card>
              </div>
            )}
            
            {activeTab === 'general' && (
              <div className="space-y-6">
                <Card className="p-6">
                  <h3 className="text-lg font-semibold text-gray-900 mb-4">General Settings</h3>
                  <p className="text-gray-600">General settings configuration coming soon...</p>
                </Card>
              </div>
            )}
            
            {activeTab === 'users' && (
              <div className="space-y-6">
                <Card className="p-6">
                  <h3 className="text-lg font-semibold text-gray-900 mb-4">Users & Permissions</h3>
                  <p className="text-gray-600">User management configuration coming soon...</p>
                </Card>
              </div>
            )}
          </>
        )}
      </Tabs>
    </div>
  );
}
