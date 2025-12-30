import { useState } from 'react';
import { X, FileText, Download, Eye, CheckCircle, XCircle, Clock } from 'lucide-react';
import { Button } from './ui/button';
import { Card, CardContent, CardHeader, CardTitle } from './ui/card';
import { StatusBadge } from './StatusBadge';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from './ui/select';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogFooter, DialogDescription } from './ui/dialog';
import type { Document, DocumentStatus } from '../lib/mockData';
import { students, getDaysUntil } from '../lib/mockData';

interface DocumentDetailProps {
  document: Document;
  onClose: () => void;
  onStatusChange: (newStatus: DocumentStatus, reason?: string) => void;
  onViewStudent: (studentId: string) => void;
}

export function DocumentDetail({ document, onClose, onStatusChange, onViewStudent }: DocumentDetailProps) {
  const [status, setStatus] = useState<DocumentStatus>(document.status);
  const [showDeclineModal, setShowDeclineModal] = useState(false);
  const [declineReason, setDeclineReason] = useState('');
  const [history] = useState([
    { date: '2024-11-01 14:23', action: 'Document created', user: 'Anna Petrenko', oldStatus: null, newStatus: 'Planned' },
    { date: '2024-11-05 09:15', action: 'Status changed', user: 'System', oldStatus: 'Planned', newStatus: 'In process' },
    { date: '2024-11-08 16:42', action: 'Status changed', user: 'Viktor Kovalchuk', oldStatus: 'In process', newStatus: 'Submitted' },
  ]);

  const student = students.find(s => s.id === document.studentId);
  const daysLeft = getDaysUntil(document.expiryDate);

  const statuses: DocumentStatus[] = ['Planned', 'In process', 'Submitted', 'Accepted', 'Rejected'];

  const handleApprove = () => {
    setStatus('Accepted');
    onStatusChange('Accepted');
  };

  const handleDecline = () => {
    if (!declineReason.trim()) return;
    setStatus('Rejected');
    onStatusChange('Rejected', declineReason);
    setShowDeclineModal(false);
    setDeclineReason('');
  };

  const handleStatusChange = (newStatus: DocumentStatus) => {
    setStatus(newStatus);
    onStatusChange(newStatus);
  };

  return (
    <>
      <div className="fixed inset-y-0 right-0 w-full md:w-[600px] bg-white border-l border-[#DFE1E6] shadow-lg z-50 overflow-y-auto">
        {/* Header */}
        <div className="sticky top-0 bg-white border-b border-[#DFE1E6] px-6 py-4 z-10">
          <div className="flex items-start justify-between mb-3">
            <div className="flex-1">
              <div className="flex items-center gap-3 mb-2">
                <FileText className="w-5 h-5 text-[#5E6C84]" />
                <h2 className="text-lg text-[#172B4D]">{document.type}</h2>
              </div>
              <div className="flex items-center gap-3">
                <StatusBadge status={status} />
                <span className="text-xs text-[#5E6C84]">ID: {document.id}</span>
              </div>
            </div>
            <button onClick={onClose} className="text-[#5E6C84] hover:text-[#172B4D]">
              <X className="w-5 h-5" />
            </button>
          </div>

          {student && (
            <div className="mt-3 pt-3 border-t border-[#DFE1E6]">
              <button
                onClick={() => onViewStudent(student.id)}
                className="text-sm text-[#0052CC] hover:text-[#0747A6] hover:underline"
              >
                {student.name}
              </button>
              <span className="text-xs text-[#5E6C84] ml-2">• {student.curator}</span>
            </div>
          )}
        </div>

        {/* Content */}
        <div className="p-6 space-y-4">
          {/* General Information */}
          <Card className="bg-white border border-[#DFE1E6]">
            <CardHeader className="border-b border-[#DFE1E6]">
              <CardTitle className="text-[#172B4D] text-sm uppercase tracking-wide">
                General Information
              </CardTitle>
            </CardHeader>
            <CardContent className="pt-4 space-y-3">
              <div className="grid grid-cols-2 gap-4">
                <div>
                  <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1">Document Type</p>
                  <p className="text-sm text-[#172B4D]">{document.type}</p>
                </div>
                <div>
                  <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1">Status</p>
                  <StatusBadge status={status} size="sm" />
                </div>
                <div>
                  <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1">Issue Date</p>
                  <p className="text-sm text-[#172B4D]">{document.issueDate}</p>
                </div>
                <div>
                  <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1">Expiry Date</p>
                  <p className="text-sm text-[#172B4D]">{document.expiryDate}</p>
                </div>
                <div>
                  <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1">Days Left</p>
                  <span className={`inline-flex items-center px-2 py-0.5 text-xs uppercase tracking-wide border ${
                    daysLeft < 0 ? 'bg-[#FFEBE6] text-[#DE350B] border-[#FF8F73]' :
                    daysLeft < 7 ? 'bg-[#FFEBE6] text-[#DE350B] border-[#FF8F73]' : 
                    daysLeft < 14 ? 'bg-[#FFF7D6] text-[#FF991F] border-[#FFAB00]' : 
                    'bg-[#E3FCEF] text-[#006644] border-[#57D9A3]'
                  }`}>
                    {daysLeft < 0 ? 'Expired' : `${daysLeft} days`}
                  </span>
                </div>
              </div>
              {document.notes && (
                <div className="pt-3 border-t border-[#DFE1E6]">
                  <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1">Notes</p>
                  <p className="text-sm text-[#172B4D]">{document.notes}</p>
                </div>
              )}
            </CardContent>
          </Card>

          {/* File/Attachment */}
          <Card className="bg-white border border-[#DFE1E6]">
            <CardHeader className="border-b border-[#DFE1E6]">
              <CardTitle className="text-[#172B4D] text-sm uppercase tracking-wide">
                Attachments
              </CardTitle>
            </CardHeader>
            <CardContent className="pt-4">
              <div className="border border-[#DFE1E6] p-3 bg-[#FAFBFC]">
                <div className="flex items-center justify-between">
                  <div className="flex items-center gap-3">
                    <FileText className="w-8 h-8 text-[#5E6C84]" />
                    <div>
                      <p className="text-sm text-[#172B4D]">{document.type}.pdf</p>
                      <p className="text-xs text-[#5E6C84]">245 KB • PDF</p>
                    </div>
                  </div>
                  <div className="flex gap-2">
                    <button className="p-2 text-[#5E6C84] hover:bg-white border border-[#DFE1E6]">
                      <Eye className="w-4 h-4" />
                    </button>
                    <button className="p-2 text-[#5E6C84] hover:bg-white border border-[#DFE1E6]">
                      <Download className="w-4 h-4" />
                    </button>
                  </div>
                </div>
              </div>
            </CardContent>
          </Card>

          {/* History */}
          <Card className="bg-white border border-[#DFE1E6]">
            <CardHeader className="border-b border-[#DFE1E6]">
              <CardTitle className="text-[#172B4D] text-sm uppercase tracking-wide">
                Activity History
              </CardTitle>
            </CardHeader>
            <CardContent className="pt-4">
              <div className="space-y-3">
                {history.map((entry, index) => (
                  <div key={index} className="flex gap-3 text-xs">
                    <div className="w-16 text-[#5E6C84] shrink-0">{entry.date.split(' ')[1]}</div>
                    <div className="flex-1">
                      <p className="text-[#172B4D]">
                        {entry.action}
                        {entry.oldStatus && entry.newStatus && (
                          <span className="text-[#5E6C84]">
                            {' '}from <span className="text-[#172B4D]">{entry.oldStatus}</span> to{' '}
                            <span className="text-[#172B4D]">{entry.newStatus}</span>
                          </span>
                        )}
                      </p>
                      <p className="text-[#5E6C84] mt-0.5">
                        {entry.date.split(' ')[0]} • {entry.user}
                      </p>
                    </div>
                  </div>
                ))}
              </div>
            </CardContent>
          </Card>

          {/* Admin Controls */}
          <Card className="bg-white border border-[#DFE1E6]">
            <CardHeader className="border-b border-[#DFE1E6]">
              <CardTitle className="text-[#172B4D] text-sm uppercase tracking-wide">
                Review Actions (Admin)
              </CardTitle>
            </CardHeader>
            <CardContent className="pt-4">
              <div className="space-y-3">
                <div>
                  <label className="text-xs text-[#5E6C84] mb-1.5 block uppercase tracking-wide">
                    Change Status
                  </label>
                  <Select value={status} onValueChange={(value) => handleStatusChange(value as DocumentStatus)}>
                    <SelectTrigger className="bg-[#FAFBFC]">
                      <SelectValue />
                    </SelectTrigger>
                    <SelectContent>
                      {statuses.map(s => (
                        <SelectItem key={s} value={s}>{s}</SelectItem>
                      ))}
                    </SelectContent>
                  </Select>
                </div>
                <div className="flex gap-3 pt-3 border-t border-[#DFE1E6]">
                  <Button
                    onClick={handleApprove}
                    className="flex-1 bg-[#36B37E] hover:bg-[#00875A] text-white text-sm"
                  >
                    <CheckCircle className="w-4 h-4 mr-2" />
                    Approve Document
                  </Button>
                  <Button
                    onClick={() => setShowDeclineModal(true)}
                    variant="outline"
                    className="flex-1 border-[#DE350B] text-[#DE350B] hover:bg-[#FFEBE6] text-sm"
                  >
                    <XCircle className="w-4 h-4 mr-2" />
                    Decline Document
                  </Button>
                </div>
              </div>
            </CardContent>
          </Card>
        </div>
      </div>

      {/* Decline Modal */}
      <Dialog open={showDeclineModal} onOpenChange={setShowDeclineModal}>
        <DialogContent className="max-w-md bg-white border border-[#DFE1E6] p-0">
          <DialogHeader className="border-b border-[#DFE1E6] px-6 py-4">
            <DialogTitle className="text-[#172B4D] text-sm uppercase tracking-wide">
              Decline Document
            </DialogTitle>
            <DialogDescription className="sr-only">
              Provide a reason for declining this document
            </DialogDescription>
          </DialogHeader>
          <div className="px-6 py-4">
            <label className="text-xs text-[#5E6C84] mb-1.5 block uppercase tracking-wide">
              Reason for Decline *
            </label>
            <textarea
              value={declineReason}
              onChange={(e) => setDeclineReason(e.target.value)}
              placeholder="Please provide a reason..."
              rows={4}
              className="w-full px-3 py-2 bg-[#FAFBFC] border border-[#DFE1E6] text-sm text-[#172B4D] placeholder-[#5E6C84] focus:outline-none focus:bg-white focus:border-[#0052CC] resize-none"
            />
          </div>
          <DialogFooter className="border-t border-[#DFE1E6] px-6 py-4">
            <Button
              variant="outline"
              onClick={() => {
                setShowDeclineModal(false);
                setDeclineReason('');
              }}
              className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7] text-sm"
            >
              Cancel
            </Button>
            <Button
              onClick={handleDecline}
              disabled={!declineReason.trim()}
              className="bg-[#DE350B] hover:bg-[#BF2600] text-white text-sm"
            >
              Decline
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Backdrop */}
      <div 
        className="fixed inset-0 bg-black/20 z-40"
        onClick={onClose}
      />
    </>
  );
}