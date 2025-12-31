import { useState } from 'react';
import { Upload, X, AlertCircle, CheckCircle2 } from 'lucide-react';
import { Button } from '../../../shared/button';
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogDescription,
  DialogFooter,
} from '../../../shared/dialog';
import { Input } from '../../../shared/input';
import { Checkbox } from '../../../shared/checkbox';
import { Label } from '../../../shared/label';
import type { ParentDocument } from '../../../shared/api/parentMockData';

interface DocumentUploadModalProps {
  open: boolean;
  onClose: () => void;
  document: ParentDocument | null;
  onUpload: (documentId: string, file: File) => void;
}

export function DocumentUploadModal({
  open,
  onClose,
  document,
  onUpload,
}: DocumentUploadModalProps) {
  const [file, setFile] = useState<File | null>(null);
  const [agreed, setAgreed] = useState(false);
  const [error, setError] = useState('');

  if (!document) return null;

  const handleSubmit = () => {
    if (!file) {
      setError('Будь ласка, оберіть файл');
      return;
    }
    if (!agreed) {
      setError('Підтвердіть, що документ відповідає вимогам');
      return;
    }

    onUpload(document.id, file);
    handleClose();
  };

  const handleClose = () => {
    setFile(null);
    setAgreed(false);
    setError('');
    onClose();
  };

  const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const selectedFile = e.target.files?.[0];
    if (selectedFile) {
      // Check file type
      const allowedTypes = ['application/pdf', 'image/jpeg', 'image/jpg', 'image/png', 'application/msword', 'application/vnd.openxmlformats-officedocument.wordprocessingml.document'];
      if (!allowedTypes.includes(selectedFile.type)) {
        setError('Недопустимий формат файлу. Дозволені: PDF, JPG, PNG, DOC, DOCX');
        setFile(null);
        return;
      }
      // Check file size (10MB limit)
      if (selectedFile.size > 10 * 1024 * 1024) {
        setError('Розмір файлу перевищує 10 МБ');
        setFile(null);
        return;
      }
      setFile(selectedFile);
      setError('');
    }
  };

  // Show warning for specific documents
  const getWarning = () => {
    if (document.title.includes('банк')) {
      return 'УВАГА: Довідка має бути ТІЛЬКИ українською мовою (не двомовна!). Сума має бути прописом.';
    }
    if (document.title.includes('несудимість')) {
      return 'УВАГА: Довідка має бути видана в період 10-20 серпня, повна форма, для іноземних установ.';
    }
    if (document.title.includes('Životopis')) {
      return 'УВАГА: Файл має бути у форматі Word (.doc або .docx), НЕ PDF.';
    }
    return null;
  };

  const warning = getWarning();

  return (
    <Dialog open={open} onOpenChange={handleClose}>
      <DialogContent className="bg-white border border-[#DFE1E6] max-w-lg">
        <DialogHeader>
          <DialogTitle className="text-[#172B4D] text-lg">{document.title}</DialogTitle>
          <DialogDescription className="text-[#5E6C84] text-sm mt-1">
            {document.phase}
          </DialogDescription>
        </DialogHeader>

        <div className="py-4 space-y-4">
          {/* Tooltip/Requirements */}
          <div className="bg-[#DEEBFF] border border-[#B3D4FF] rounded-md p-3">
            <div className="flex gap-2">
              <AlertCircle className="w-5 h-5 text-[#0052CC] flex-shrink-0 mt-0.5" />
              <div className="text-sm text-[#172B4D]">
                <p className="font-medium mb-1">Вимоги:</p>
                <p className="text-[#5E6C84]">{document.tooltip}</p>
                {document.allowedDateRange && (
                  <p className="text-[#0052CC] mt-2">
                    Дозволений період: {document.allowedDateRange}
                  </p>
                )}
              </div>
            </div>
          </div>

          {/* Warning banner */}
          {warning && (
            <div className="bg-[#FFF7E6] border border-[#FFAB00] rounded-md p-3">
              <div className="flex gap-2">
                <AlertCircle className="w-5 h-5 text-[#FF8B00] flex-shrink-0" />
                <p className="text-sm text-[#172B4D]">{warning}</p>
              </div>
            </div>
          )}

          {/* Requirements checklist */}
          <div className="space-y-2">
            <p className="text-xs text-[#5E6C84] uppercase tracking-wide">Перевірте перед завантаженням:</p>
            <div className="space-y-1 text-sm text-[#172B4D]">
              <div className="flex items-start gap-2">
                <CheckCircle2 className="w-4 h-4 text-[#00875A] flex-shrink-0 mt-0.5" />
                <span>Формат файлу: {document.requirement.includes('Word') ? 'DOC/DOCX' : 'PDF або JPG/PNG'}</span>
              </div>
              <div className="flex items-start gap-2">
                <CheckCircle2 className="w-4 h-4 text-[#00875A] flex-shrink-0 mt-0.5" />
                <span>Розмір файлу не більше 10 МБ</span>
              </div>
              <div className="flex items-start gap-2">
                <CheckCircle2 className="w-4 h-4 text-[#00875A] flex-shrink-0 mt-0.5" />
                <span>Документ читабельний і містить всі сторінки</span>
              </div>
            </div>
          </div>

          {/* File upload */}
          <div>
            <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
              Файл *
            </Label>
            <Input
              type="file"
              onChange={handleFileChange}
              className="hidden"
              id="doc-upload"
              accept=".pdf,.jpg,.jpeg,.png,.doc,.docx"
            />
            <label
              htmlFor="doc-upload"
              className="flex items-center justify-center gap-2 w-full px-4 py-3 bg-[#FAFBFC] border-2 border-dashed border-[#DFE1E6] rounded-md cursor-pointer hover:bg-white hover:border-[#0052CC] transition-colors"
            >
              <Upload className="w-5 h-5 text-[#5E6C84]" />
              <span className="text-sm text-[#172B4D]">
                {file ? file.name : 'Оберіть файл або перетягніть сюди'}
              </span>
            </label>
            {file && (
              <div className="mt-2 flex items-center justify-between px-3 py-2 bg-[#E3FCEF] border border-[#57D9A3] rounded-md">
                <p className="text-[#006644] text-sm truncate flex-1">
                  {file.name} ({(file.size / 1024).toFixed(1)} КБ)
                </p>
                <button
                  onClick={() => {
                    setFile(null);
                    setError('');
                  }}
                  className="text-[#006644] hover:text-[#004433] ml-2"
                >
                  <X className="w-4 h-4" />
                </button>
              </div>
            )}
          </div>

          {/* Consent checkbox */}
          <div className="flex items-start gap-2">
            <Checkbox
              id="agree"
              checked={agreed}
              onCheckedChange={(checked) => setAgreed(checked as boolean)}
              className="mt-1"
            />
            <label
              htmlFor="agree"
              className="text-sm text-[#172B4D] cursor-pointer"
            >
              Підтверджую, що документ відповідає всім вимогам і готовий до перевірки куратором
            </label>
          </div>

          {/* Error message */}
          {error && (
            <div className="bg-[#FFEBE6] border border-[#FF8F73] rounded-md p-3">
              <p className="text-sm text-[#DE350B]">{error}</p>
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
            Завантажити
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}
