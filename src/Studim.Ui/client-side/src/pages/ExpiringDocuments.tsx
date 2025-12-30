import { useState } from 'react';
import { Link } from 'react-router-dom';
import { Card, CardContent } from '../components/ui/card';
import { Button } from '../components/ui/button';
import { Badge } from '../components/ui/badge';
import { AlertCircle, FileText, ArrowRight } from 'lucide-react';
import { documents, getDaysUntilExpiry, getExpiryColor, getDocumentStatusColor } from '../lib/mock-data';

export function ExpiringDocuments() {
  const [daysFilter, setDaysFilter] = useState(30);

  const filteredDocuments = documents.filter(doc => {
    const days = getDaysUntilExpiry(doc.expiryDate);
    return days >= 0 && days <= daysFilter;
  }).sort((a, b) => getDaysUntilExpiry(a.expiryDate) - getDaysUntilExpiry(b.expiryDate));

  return (
    <div className="p-8 space-y-6">
      {/* Header */}
      <div>
        <h1 className="text-neutral-900 mb-1">Expiring Documents</h1>
        <p className="text-neutral-500">Track and manage documents nearing expiration</p>
      </div>

      {/* Filters */}
      <Card>
        <CardContent className="p-6">
          <div className="flex items-center gap-3">
            <p className="text-sm text-neutral-600">Show documents expiring within:</p>
            <div className="flex gap-2">
              {[7, 14, 30, 60, 90].map((days) => (
                <Button
                  key={days}
                  variant={daysFilter === days ? 'default' : 'outline'}
                  size="sm"
                  onClick={() => setDaysFilter(days)}
                  className={daysFilter === days ? 'bg-blue-600 hover:bg-blue-700' : ''}
                >
                  {days} days
                </Button>
              ))}
            </div>
          </div>
        </CardContent>
      </Card>

      {/* Stats */}
      <div className="grid grid-cols-1 md:grid-cols-4 gap-6">
        <Card>
          <CardContent className="p-6">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm text-neutral-600 mb-1">Expires in 7 days</p>
                <p className="text-2xl text-red-600">
                  {documents.filter(d => {
                    const days = getDaysUntilExpiry(d.expiryDate);
                    return days >= 0 && days <= 7;
                  }).length}
                </p>
              </div>
              <AlertCircle className="w-8 h-8 text-red-500" />
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardContent className="p-6">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm text-neutral-600 mb-1">Expires in 14 days</p>
                <p className="text-2xl text-orange-600">
                  {documents.filter(d => {
                    const days = getDaysUntilExpiry(d.expiryDate);
                    return days >= 0 && days <= 14;
                  }).length}
                </p>
              </div>
              <AlertCircle className="w-8 h-8 text-orange-500" />
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardContent className="p-6">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm text-neutral-600 mb-1">Expires in 30 days</p>
                <p className="text-2xl text-yellow-600">
                  {documents.filter(d => {
                    const days = getDaysUntilExpiry(d.expiryDate);
                    return days >= 0 && days <= 30;
                  }).length}
                </p>
              </div>
              <AlertCircle className="w-8 h-8 text-yellow-500" />
            </div>
          </CardContent>
        </Card>

        <Card>
          <CardContent className="p-6">
            <div className="flex items-center justify-between">
              <div>
                <p className="text-sm text-neutral-600 mb-1">Total Documents</p>
                <p className="text-2xl text-neutral-900">{documents.length}</p>
              </div>
              <FileText className="w-8 h-8 text-neutral-400" />
            </div>
          </CardContent>
        </Card>
      </div>

      {/* Documents Table */}
      <Card>
        <CardContent className="p-0">
          <div className="overflow-x-auto">
            <table className="w-full">
              <thead>
                <tr className="border-b border-neutral-200 bg-neutral-50">
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Student</th>
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Curator</th>
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Document Type</th>
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Issue Date</th>
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Expiry Date</th>
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Days Left</th>
                  <th className="text-left py-3 px-6 text-sm text-neutral-600">Status</th>
                  <th className="text-right py-3 px-6 text-sm text-neutral-600">Actions</th>
                </tr>
              </thead>
              <tbody>
                {filteredDocuments.length === 0 ? (
                  <tr>
                    <td colSpan={8} className="py-12 text-center text-neutral-500">
                      <FileText className="w-12 h-12 mx-auto mb-3 text-neutral-300" />
                      <p>No documents expiring within the selected timeframe</p>
                    </td>
                  </tr>
                ) : (
                  filteredDocuments.map((doc) => {
                    const daysLeft = getDaysUntilExpiry(doc.expiryDate);
                    return (
                      <tr key={doc.id} className="border-b border-neutral-100 hover:bg-neutral-50">
                        <td className="py-4 px-6">
                          <Link to={`/students/${doc.studentId}`} className="text-blue-600 hover:underline">
                            {doc.studentName}
                          </Link>
                        </td>
                        <td className="py-4 px-6 text-neutral-700">{doc.curator}</td>
                        <td className="py-4 px-6 text-neutral-900">{doc.type}</td>
                        <td className="py-4 px-6 text-neutral-700">{doc.issueDate}</td>
                        <td className="py-4 px-6 text-neutral-700">{doc.expiryDate}</td>
                        <td className="py-4 px-6">
                          <span className={`flex items-center gap-1 ${getExpiryColor(daysLeft)}`}>
                            {daysLeft <= 7 && <AlertCircle className="w-4 h-4" />}
                            {daysLeft > 0 ? `${daysLeft} days` : daysLeft === 0 ? 'Today' : 'Expired'}
                          </span>
                        </td>
                        <td className="py-4 px-6">
                          <Badge className={getDocumentStatusColor(doc.status)}>
                            {doc.status}
                          </Badge>
                        </td>
                        <td className="py-4 px-6 text-right">
                          <Link to={`/students/${doc.studentId}`}>
                            <Button variant="ghost" size="sm">
                              View Student
                              <ArrowRight className="w-4 h-4 ml-2" />
                            </Button>
                          </Link>
                        </td>
                      </tr>
                    );
                  })
                )}
              </tbody>
            </table>
          </div>
        </CardContent>
      </Card>
    </div>
  );
}
