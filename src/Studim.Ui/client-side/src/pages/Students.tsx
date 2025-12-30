import { useState } from 'react';
import { Link } from 'react-router-dom';
import { Card, CardContent } from '../components/ui/card';
import { Button } from '../components/ui/button';
import { Input } from '../components/ui/input';
import { Badge } from '../components/ui/badge';
import { Plus, Search, Phone, AlertCircle, ArrowRight } from 'lucide-react';
import { students, getStageColor, type StudentStage } from '../lib/mock-data';

export function Students() {
  const [searchQuery, setSearchQuery] = useState('');
  const [selectedStage, setSelectedStage] = useState<StudentStage | 'all'>('all');

  const stages: (StudentStage | 'all')[] = [
    'all',
    'ЗАЯВА',
    'ЗАРАХУВАННЯ',
    'ПЕРЕЇЗД',
    'ЛЕГАЛІЗАЦІЯ',
    'АРХІВ',
  ];

  const filteredStudents = students.filter((student) => {
    const matchesSearch = 
      student.name.toLowerCase().includes(searchQuery.toLowerCase()) ||
      student.email.toLowerCase().includes(searchQuery.toLowerCase()) ||
      student.phone.includes(searchQuery);
    
    const matchesStage = selectedStage === 'all' || student.stage === selectedStage;
    
    return matchesSearch && matchesStage;
  });

  return (
    <div className="p-8 space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-neutral-900 mb-1">Students</h1>
          <p className="text-neutral-500">Manage all student enrollments</p>
        </div>
        <Button className="bg-blue-600 hover:bg-blue-700">
          <Plus className="w-4 h-4 mr-2" />
          Add Student
        </Button>
      </div>

      {/* Filters */}
      <Card>
        <CardContent className="p-6">
          <div className="space-y-4">
            {/* Search */}
            <div className="relative max-w-md">
              <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-neutral-400" />
              <Input
                type="search"
                placeholder="Search by name, email, or phone..."
                value={searchQuery}
                onChange={(e) => setSearchQuery(e.target.value)}
                className="pl-9"
              />
            </div>

            {/* Stage Filter */}
            <div className="flex flex-wrap gap-2">
              {stages.map((stage) => (
                <Button
                  key={stage}
                  variant={selectedStage === stage ? 'default' : 'outline'}
                  size="sm"
                  onClick={() => setSelectedStage(stage)}
                  className={selectedStage === stage ? 'bg-blue-600 hover:bg-blue-700' : ''}
                >
                  {stage === 'all' ? 'All Stages' : stage}
                </Button>
              ))}
            </div>
          </div>
        </CardContent>
      </Card>

      {/* Results Count */}
      <div className="flex items-center justify-between">
        <p className="text-sm text-neutral-600">
          Showing {filteredStudents.length} of {students.length} students
        </p>
      </div>

      {/* Students Table */}
      <Card>
        <CardContent className="p-0">
          <div className="overflow-x-auto">
            <table className="w-full">
              <thead>
                <tr className="border-b border-neutral-200 bg-neutral-50">
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Student Name</th>
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Stage</th>
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Curator</th>
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">City / University</th>
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Alerts</th>
                  <th className="text-right py-3 px-6 text-sm text-neutral-600">Actions</th>
                </tr>
              </thead>
              <tbody>
                {filteredStudents.length === 0 ? (
                  <tr>
                    <td colSpan={6} className="py-12 text-center text-neutral-500">
                      <Search className="w-12 h-12 mx-auto mb-3 text-neutral-300" />
                      <p>No students found</p>
                    </td>
                  </tr>
                ) : (
                  filteredStudents.map((student) => (
                    <tr key={student.id} className="border-b border-neutral-100 hover:bg-neutral-50">
                      <td className="py-4 px-6">
                        <div>
                          <div className="text-neutral-900">{student.name}</div>
                          <div className="text-sm text-neutral-500">{student.email}</div>
                        </div>
                      </td>
                      <td className="py-4 px-6">
                        <Badge className={getStageColor(student.stage)}>
                          {student.stage}
                        </Badge>
                      </td>
                      <td className="py-4 px-6 text-neutral-700">{student.curator}</td>
                      <td className="py-4 px-6">
                        <div>
                          <div className="text-neutral-900">{student.city}</div>
                          <div className="text-sm text-neutral-500">{student.university}</div>
                        </div>
                      </td>
                      <td className="py-4 px-6">
                        <div className="flex items-center gap-2">
                          {student.hasExpiringDocs && (
                            <div className="flex items-center gap-1 text-orange-600" title="Has expiring documents">
                              <AlertCircle className="w-4 h-4" />
                            </div>
                          )}
                          {student.hasSlovakPhone && (
                            <div className="flex items-center gap-1 text-green-600" title="Has Slovak phone">
                              <Phone className="w-4 h-4" />
                            </div>
                          )}
                          {!student.hasExpiringDocs && !student.hasSlovakPhone && (
                            <span className="text-neutral-400">—</span>
                          )}
                        </div>
                      </td>
                      <td className="py-4 px-6 text-right">
                        <Link to={`/students/${student.id}`}>
                          <Button variant="ghost" size="sm">
                            View Profile
                            <ArrowRight className="w-4 h-4 ml-2" />
                          </Button>
                        </Link>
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