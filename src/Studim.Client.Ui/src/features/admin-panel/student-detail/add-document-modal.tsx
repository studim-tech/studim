import { useState } from 'react';
import { X, Upload } from 'lucide-react';
import { Button } from '../../../shared/button';
import { Dialog, DialogContent, DialogHeader, DialogTitle, DialogDescription, DialogFooter } from '../../../shared/dialog';
import { Input } from '../../../shared/input';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '../../../shared/select';
import { Textarea } from '../../../shared/textarea';
import { Label } from '../../../shared/label';
import type { DocumentType, DocumentStatus } from '../../../shared/api/mockData';

interface AddDocumentModalProps {
  isOpen: boolean;
  onClose: () => void;
  onAdd: (documentData: {
    type: DocumentType;
    status: DocumentStatus;
    expiryDate: string;
    notes?: string;
    file?: File | null;
    studentId?: string;
  }) => void;
  studentName?: string;
  studentId?: string;
  showStudentSelector?: boolean;
  students?: Array<{ id: string; name: string; city: string }>;
}

const documentTypes: DocumentType[] = [
  'Підтвердження навчання',
  'Довідка про несудимість',
  'Страхування',
  'Картка проживання',
  'Паспорт',
  'Навчальна віза',
  'Медичний сертифікат'
];

const documentStatuses: DocumentStatus[] = [
  'Завантажено',
  'Надіслано',
  'Отримано',
  'Прийнято',
  'Відхилено'
];

export function AddDocumentModal({ isOpen, onClose, onAdd, studentName, studentId, showStudentSelector, students }: AddDocumentModalProps) {
  const [type, setType] = useState<DocumentType | ''>('');
  const [status, setStatus] = useState<DocumentStatus>('Завантажено');
  const [expiryDate, setExpiryDate] = useState('');
  const [notes, setNotes] = useState('');
  const [errors, setErrors] = useState<Record<string, string>>({});
  const [file, setFile] = useState<File | null>(null);
  const [selectedStudentId, setSelectedStudentId] = useState<string | ''>(studentId || '');

  const handleSubmit = () => {
    const newErrors: Record<string, string> = {};

    if (!type) {
      newErrors.type = 'Тип документа обов\'язковий';
    }
    if (!expiryDate) {
      newErrors.expiryDate = 'Дата закінчення обов\'язкова';
    }

    if (Object.keys(newErrors).length > 0) {
      setErrors(newErrors);
      return;
    }

    onAdd({
      type: type as DocumentType,
      status,
      expiryDate,
      notes: notes.trim() || undefined,
      file,
      studentId: selectedStudentId || undefined
    });

    handleClose();
  };

  const handleClose = () => {
    setType('');
    setStatus('Завантажено');
    setExpiryDate('');
    setNotes('');
    setErrors({});
    setFile(null);
    onClose();
  };

  return (
    <Dialog open={isOpen} onOpenChange={handleClose}>
      <DialogContent className="bg-white border border-[#DFE1E6] max-w-lg">
        <DialogHeader>
          <DialogTitle className="text-[#172B4D] text-lg">Додати документ</DialogTitle>
          <DialogDescription className="text-[#5E6C84] text-sm mt-1">
            {studentName ? `Додати новий документ для ${studentName}` : 'Додати новий документ'}
          </DialogDescription>
        </DialogHeader>

        <div className="py-4 space-y-4">
          {/* Document Type */}
          <div>
            <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
              Тип документа *
            </Label>
            <Select value={type} onValueChange={(value: string) => {
              setType(value as DocumentType);
              setErrors({ ...errors, type: '' });
            }}>
              <SelectTrigger className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] focus:bg-white focus:border-[#0052CC]">
                <SelectValue placeholder="Оберіть тип документа" />
              </SelectTrigger>
              <SelectContent>
                {documentTypes.map((docType) => (
                  <SelectItem key={docType} value={docType}>
                    {docType}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
            {errors.type && (
              <p className="text-[#DE350B] text-xs mt-1">{errors.type}</p>
            )}
          </div>

          {/* Status */}
          <div>
            <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
              Статус
            </Label>
            <Select value={status} onValueChange={(value: string) => setStatus(value as DocumentStatus)}>
              <SelectTrigger className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] focus:bg-white focus:border-[#0052CC]">
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                {documentStatuses.map((docStatus) => (
                  <SelectItem key={docStatus} value={docStatus}>
                    {docStatus}
                  </SelectItem>
                ))}
              </SelectContent>
            </Select>
          </div>

          {/* Expiry Date */}
          <div>
            <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
              Дата закінчення *
            </Label>
            <Input
              type="date"
              value={expiryDate}
              onChange={(e) => {
                setExpiryDate(e.target.value);
                setErrors({ ...errors, expiryDate: '' });
              }}
              className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] focus:bg-white focus:border-[#0052CC]"
            />
            {errors.expiryDate && (
              <p className="text-[#DE350B] text-xs mt-1">{errors.expiryDate}</p>
            )}
          </div>

          {/* Notes */}
          <div>
            <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
              Примітки
            </Label>
            <Textarea
              placeholder="Додайте додаткові примітки..."
              value={notes}
              onChange={(e) => setNotes(e.target.value)}
              className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] placeholder-[#5E6C84] focus:bg-white focus:border-[#0052CC] min-h-[80px]"
            />
          </div>

          {/* File Upload */}
          <div>
            <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
              Завантажити документ
            </Label>
            <div className="relative">
              <Input
                type="file"
                onChange={(e) => {
                  const files = e.target.files;
                  if (files && files.length > 0) {
                    setFile(files[0]);
                  }
                }}
                className="hidden"
                id="file-upload"
                accept=".pdf,.doc,.docx,.jpg,.jpeg,.png"
              />
              <label
                htmlFor="file-upload"
                className="flex items-center justify-center gap-2 w-full px-4 py-2 bg-[#FAFBFC] border border-[#DFE1E6] rounded-md cursor-pointer hover:bg-white hover:border-[#0052CC] transition-colors text-sm text-[#172B4D]"
              >
                <Upload className="w-4 h-4 text-[#5E6C84]" />
                {file ? file.name : 'Оберіть файл або перетягніть'}
              </label>
            </div>
            {file && (
              <div className="mt-2 flex items-center justify-between px-3 py-2 bg-[#E3FCEF] border border-[#57D9A3] rounded-md">
                <p className="text-[#006644] text-xs truncate flex-1">
                  {file.name} ({(file.size / 1024).toFixed(1)} КБ)
                </p>
                <button
                  onClick={() => setFile(null)}
                  className="text-[#006644] hover:text-[#004433] ml-2"
                >
                  <X className="w-4 h-4" />
                </button>
              </div>
            )}
          </div>

          {/* Student Selector */}
          {showStudentSelector && students && (
            <div>
              <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                Студент
              </Label>
              <Select value={selectedStudentId} onValueChange={(value: string) => setSelectedStudentId(value)}>
                <SelectTrigger className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] focus:bg-white focus:border-[#0052CC]">
                  <SelectValue placeholder="Оберіть студента" />
                </SelectTrigger>
                <SelectContent>
                  {students.map((student) => (
                    <SelectItem key={student.id} value={student.id}>
                      {student.name} ({student.city})
                    </SelectItem>
                  ))}
                </SelectContent>
              </Select>
            </div>
          )}
        </div>

        <DialogFooter>
          <Button
            variant="outline"
            onClick={handleClose}
            className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7]"
          >
            Скасувати
          </Button>
          <Button
            onClick={handleSubmit}
            className="bg-[#0052CC] hover:bg-[#0747A6] text-white"
          >
            Додати документ
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}