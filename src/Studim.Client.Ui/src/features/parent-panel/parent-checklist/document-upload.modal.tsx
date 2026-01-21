import React, { useEffect, useState } from "react";
import { Upload, X, AlertCircle, Loader2 } from "lucide-react";
import { Button } from "../../../shared/button";
import { Input } from "../../../shared/input";
import { Checkbox } from "../../../shared/checkbox";
import { Label } from "../../../shared/label";
import { useCreateMeDocument } from "../../../shared/api/documents";
import { DocumentTypeListItem } from "../../../shared/api/documentTypes";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogDescription,
  DialogFooter,
} from "../../../shared/dialog";

interface DocumentUploadModalProps {
  open: boolean;
  onClose: () => void;
  documentType: DocumentTypeListItem | null;
}

const ALLOWED_TYPES = new Set([
  "application/pdf",
  "image/jpeg",
  "image/jpg",
  "image/png",
  "application/msword",
  "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
]);

const MAX_FILE_SIZE = 10 * 1024 * 1024; // 10MB

export function DocumentUploadModal({ open, onClose, documentType }: DocumentUploadModalProps) {
  const [files, setFiles] = useState<File[]>([]);
  const [agreed, setAgreed] = useState(false);
  const [error, setError] = useState<string>("");

  const uploadMutation = useCreateMeDocument();

  useEffect(() => {
    if (!open) {
      setFiles([]);
      setAgreed(false);
      setError("");
      uploadMutation.reset();
    }
  }, [open]);

  const validateFile = (selectedFile: File): string | null => {
    if (!ALLOWED_TYPES.has(selectedFile.type)) {
      return "Непідтримуваний тип файлу. Дозволені: PDF, JPG, PNG, DOC, DOCX";
    }

    if (selectedFile.size > MAX_FILE_SIZE) {
      return `Файл занадто великий. Максимальний розмір: ${MAX_FILE_SIZE / 1024 / 1024} МБ`;
    }

    return null;
  };

  const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const selectedFiles = Array.from(e.target.files || []);
    if (selectedFiles.length === 0) return;

    const validFiles: File[] = [];
    const errors: string[] = [];

    for (const file of selectedFiles) {
      const validationError = validateFile(file);
      if (validationError) {
        errors.push(`${file.name}: ${validationError}`);
      } else {
        validFiles.push(file);
      }
    }

    if (errors.length > 0) {
      setError(errors.join("\n"));
    } else {
      setError("");
    }

    setFiles((prev) => [...prev, ...validFiles]);
  };

  const removeFile = (index: number) => {
    setFiles((prev) => prev.filter((_, i) => i !== index));
    setError("");
  };

  const handleClose = () => {
    if (!uploadMutation.isPending) {
      onClose();
    }
  };

  const handleSubmit = async () => {
    if (files.length === 0) {
      setError("Оберіть хоча б один файл");
      return;
    }

    if (!agreed) {
      setError("Підтвердіть, що документи відповідають вимогам");
      return;
    }

    if (!documentType) {
      setError("Не вибрано тип документа");
      return;
    }

    setError("");

    try {
      await uploadMutation.mutateAsync({
        typeId: documentType.id,
        files: files,
      });
      onClose();
    } catch (e) {
      setError(e instanceof Error ? e.message : "Помилка завантаження");
    }
  };

  const canSubmit = files.length > 0 && agreed && !uploadMutation.isPending;
  const isPending = uploadMutation.isPending;

  if (!documentType) return null;

  return (
    <Dialog open={open} onOpenChange={handleClose}>
      <DialogContent className="bg-white border border-[#DFE1E6] max-w-lg">
        <DialogHeader>
          <DialogTitle className="text-[#172B4D] text-lg">{documentType.name}</DialogTitle>
          <DialogDescription className="text-[#5E6C84] text-sm mt-1">
            {documentType.stage || "Завантажте необхідний документ"}
          </DialogDescription>
        </DialogHeader>

        <div className="py-4 space-y-4">
          {documentType.description && (
            <div className="bg-[#DEEBFF] border border-[#B3D4FF] rounded-md p-3">
              <div className="flex gap-2">
                <AlertCircle className="w-5 h-5 text-[#0052CC] flex-shrink-0 mt-0.5" />
                <p className="text-sm text-[#172B4D]">{documentType.description}</p>
              </div>
            </div>
          )}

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
              disabled={isPending}
              multiple
            />

            <label
              htmlFor="doc-upload"
              className={`flex items-center justify-center gap-2 w-full px-4 py-3 bg-[#FAFBFC] border-2 border-dashed rounded-md cursor-pointer transition-colors
                ${isPending ? "opacity-60 cursor-not-allowed" : "border-[#DFE1E6] hover:bg-white hover:border-[#0052CC]"}`}
            >
              <Upload className="w-5 h-5 text-[#5E6C84]" />
              <span className="text-sm text-[#172B4D]">
                {files.length > 0 ? `Обрано файлів: ${files.length}` : "Оберіть файли"}
              </span>
            </label>

            {files.length > 0 && (
              <div className="mt-2 space-y-2">
                {files.map((file, index) => (
                  <div key={index} className="flex items-center justify-between px-3 py-2 bg-[#E3FCEF] border border-[#57D9A3] rounded-md">
                    <p className="text-[#006644] text-sm truncate flex-1">
                      {file.name} ({(file.size / 1024).toFixed(1)} КБ)
                    </p>
                    <button
                      onClick={() => removeFile(index)}
                      className="text-[#006644] hover:text-[#004433] ml-2"
                      disabled={isPending}
                    >
                      <X className="w-4 h-4" />
                    </button>
                  </div>
                ))}
              </div>
            )}
          </div>

          <div className="flex items-start gap-2">
            <Checkbox
              id="agree"
              checked={agreed}
              onCheckedChange={(checked: boolean) => setAgreed(checked as boolean)}
              className="mt-1"
              disabled={isPending}
            />
            <label htmlFor="agree" className="text-sm text-[#172B4D] cursor-pointer">
              Підтверджую, що документи відповідають вимогам
            </label>
          </div>

          {(error || uploadMutation.isError) && (
            <div className="bg-[#FFEBE6] border border-[#FF8F73] rounded-md p-3">
              <p className="text-sm text-[#DE350B]">
                {error || uploadMutation.error?.message || "Помилка завантаження"}
              </p>
            </div>
          )}
        </div>

        <DialogFooter>
          <Button
            variant="outline"
            onClick={handleClose}
            className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7]"
            disabled={isPending}
          >
            Скасувати
          </Button>

          <Button
            onClick={handleSubmit}
            className="bg-[#0052CC] hover:bg-[#0747A6] text-white"
            disabled={!canSubmit}
          >
            {isPending ? (
              <>
                <Loader2 className="w-4 h-4 mr-2 animate-spin" />
                Завантаження...
              </>
            ) : (
              "Завантажити"
            )}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  );
}