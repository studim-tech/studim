import { useState } from 'react';
import { Link } from 'react-router-dom';
import { Card, CardContent } from '../components/ui/card';
import { Button } from '../components/ui/button';
import { Badge } from '../components/ui/badge';
import { Plus, Calendar, Shield, Stethoscope, ArrowRight } from 'lucide-react';
import { visits, getVisitStatusColor, type Visit } from '../lib/mock-data';

export function Visits() {
  const [typeFilter, setTypeFilter] = useState<'all' | 'Police' | 'Medical'>('all');

  const filteredVisits = visits.filter(visit => 
    typeFilter === 'all' || visit.type === typeFilter
  ).sort((a, b) => new Date(b.dateTime).getTime() - new Date(a.dateTime).getTime());

  const policeVisits = visits.filter(v => v.type === 'Police');
  const medicalVisits = visits.filter(v => v.type === 'Medical');
  
  const upcomingVisits = visits.filter(v => new Date(v.dateTime) > new Date());

  return (
    <div className="p-8 space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-neutral-900 mb-1">Visits</h1>
          <p className="text-neutral-500">Manage police and medical visits</p>
        </div>
        <Button className="bg-blue-600 hover:bg-blue-700">
          <Plus className="w-4 h-4 mr-2" />
          Schedule Visit
        </Button>
      </div>

      {/* Stats */}
      <div className="grid grid-cols-1 md:grid-cols-4 gap-6">
        <Card>
          <CardContent className="p-6">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm text-neutral-600 mb-1">Total Visits</p>
                <p className="text-2xl text-neutral-900">{visits.length}</p>
              </div>
              <Calendar className="w-8 h-8 text-neutral-400" />
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardContent className="p-6">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm text-neutral-600 mb-1">Upcoming</p>
                <p className="text-2xl text-blue-600">{upcomingVisits.length}</p>
              </div>
              <Calendar className="w-8 h-8 text-blue-500" />
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardContent className="p-6">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm text-neutral-600 mb-1">Police Visits</p>
                <p className="text-2xl text-blue-600">{policeVisits.length}</p>
              </div>
              <Shield className="w-8 h-8 text-blue-500" />
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardContent className="p-6">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm text-neutral-600 mb-1">Medical Visits</p>
                <p className="text-2xl text-purple-600">{medicalVisits.length}</p>
              </div>
              <Stethoscope className="w-8 h-8 text-purple-500" />
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Filters */}
      <Card>
        <CardContent className="p-6">
          <div className="flex items-center gap-3">
            <p className="text-sm text-neutral-600">Filter by type:</p>
            <div className="flex gap-2">
              <Button
                variant={typeFilter === 'all' ? 'default' : 'outline'}
                size="sm"
                onClick={() => setTypeFilter('all')}
                className={typeFilter === 'all' ? 'bg-blue-600 hover:bg-blue-700' : ''}
              >
                All Visits
              </Button>
              <Button
                variant={typeFilter === 'Police' ? 'default' : 'outline'}
                size="sm"
                onClick={() => setTypeFilter('Police')}
                className={typeFilter === 'Police' ? 'bg-blue-600 hover:bg-blue-700' : ''}
              >
                <Shield className="w-4 h-4 mr-2" />
                Police
              </Button>
              <Button
                variant={typeFilter === 'Medical' ? 'default' : 'outline'}
                size="sm"
                onClick={() => setTypeFilter('Medical')}
                className={typeFilter === 'Medical' ? 'bg-blue-600 hover:bg-blue-700' : ''}
              >
                <Stethoscope className="w-4 h-4 mr-2" />
                Medical
              </Button>
            </div>
          </div>
        </CardContent>
      </Card>

      {/* Visits Table */}
      <Card>
        <CardContent className="p-0">
          <div className="overflow-x-auto">
            <table className="w-full">
              <thead>
                <tr className="border-b border-neutral-200 bg-neutral-50">
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Date & Time</th>
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Type</th>
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">City</th>
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Student</th>
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Curator</th>
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Status</th>
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Notes</th>
                  <th className="text-right py-3 px-6 text-sm text-neutral-600">Actions</th>
                </tr>
              </thead>
              <tbody>
                {filteredVisits.length === 0 ? (
                  <tr>
                    <td colSpan={8} className="py-12 text-center text-neutral-500">
                      <Calendar className="w-12 h-12 mx-auto mb-3 text-neutral-300" />
                      <p>No visits found</p>
                    </td>
                  </tr>
                ) : (
                  filteredVisits.map((visit) => (
                    <tr key={visit.id} className="border-b border-neutral-100 hover:bg-neutral-50">
                      <td className="py-4 px-6 text-neutral-900">{visit.dateTime}</td>
                      <td className="py-4 px-6">
                        <Badge variant="outline" className={
                          visit.type === 'Police' 
                            ? 'bg-blue-50 text-blue-700 border-blue-200' 
                            : 'bg-purple-50 text-purple-700 border-purple-200'
                        }>
                          {visit.type === 'Police' && <Shield className="w-3 h-3 mr-1" />}
                          {visit.type === 'Medical' && <Stethoscope className="w-3 h-3 mr-1" />}
                          {visit.type}
                        </Badge>
                      </td>
                      <td className="py-4 px-6 text-neutral-700">{visit.city}</td>
                      <td className="py-4 px-6">
                        <Link to={`/students/${visit.studentId}`} className="text-blue-600 hover:underline">
                          {visit.studentName}
                        </Link>
                      </td>
                      <td className="py-4 px-6 text-neutral-700">{visit.curator}</td>
                      <td className="py-4 px-6">
                        <Badge className={getVisitStatusColor(visit.status)}>
                          {visit.status}
                        </Badge>
                      </td>
                      <td className="py-4 px-6 text-sm text-neutral-600">
                        {visit.notes || '—'}
                      </td>
                      <td className="py-4 px-6 text-right">
                        <Link to={`/students/${visit.studentId}`}>
                          <Button variant="ghost" size="sm">
                            View Student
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
