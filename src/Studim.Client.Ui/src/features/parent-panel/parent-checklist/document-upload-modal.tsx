import { useEffect, useMemo, useState } from "react";
import { Upload, X, AlertCircle, Loader2 } from "lucide-react";
import { Button } from "../../../shared/button";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogDescription,
  DialogFooter,
} from "../../../shared/dialog";
import { Input } from "../../../shared/input";
import { Checkbox } from "../../../shared/checkbox";
import { Label } from "../../../shared/label";
import { useUpdateMyDocumentTypeFiles } from "../../../shared/api/documents";

type UploadTarget = {
  typeId: number;
  title: string;
  phase?: string;
  tooltip?: string;
};

interface DocumentUploadModalProps {
  open: boolean;
  onClose: () => void;
  document: UploadTarget | null;
}

const ALLOWED_TYPES = new Set([
  "application/pdf",
  "image/jpeg",
  "image/jpg",
  "image/png",
  "application/msword",
  "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
]);

export function DocumentUploadModal({ open, onClose, document }: DocumentUploadModalProps) {
  const [file, setFile] = useState<File | null>(null);
  const [agreed, setAgreed] = useState(false);
  const [error, setError] = useState<string>("");

  const uploadMutation = useUpdateMyDocumentTypeFiles();

  // reset when closing/opening or changing document
  useEffect(() => {
    if (!open) {
      setFile(null);
      setAgreed(false);
      setError("");
      uploadMutation.reset();
    }
  }, [open]); // eslint-disable-line react-hooks/exhaustive-deps

  const isPending = uploadMutation.isPending;

  const canSubmit = useMemo(() => {
    return Boolean(document && file && agreed && !isPending);
  }, [document, file, agreed, isPending]);

  if (!document) return null;

  const validateFile = (f: File): string | null => {
    if (!ALLOWED_TYPES.has(f.type)) {
      return "Недопустимий формат. Дозволені: PDF, JPG, PNG, DOC, DOCX";
    }
    if (f.size > 10 * 1024 * 1024) {
      return "Розмір файлу перевищує 10 МБ";
    }
    return null;
  };

  const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const selected = e.target.files?.[0] || null;
    if (!selected) return;

    const validationError = validateFile(selected);
    if (validationError) {
      setError(validationError);
      setFile(null);
      return;
    }

    setFile(selected);
    setError("");
  };

  const handleClose = () => {
    if (isPending) return; 
    onClose();
  };

  const handleSubmit = async () => {
    if (!file) return setError("Оберіть файл");
    if (!agreed) return setError("Підтвердіть, що документ відповідає вимогам");

    setError("");

    try {
      await uploadMutation.mutateAsync({
        typeId: document.typeId,
        files: [file],
      });
      onClose(); 
    } catch (e) {
      setError(e instanceof Error ? e.message : "Помилка завантаження");
    }
  };

  return (
    <Dialog open={open} onOpenChange={handleClose}>
      <DialogContent className="bg-white border border-[#DFE1E6] max-w-lg">
        <DialogHeader>
          <DialogTitle className="text-[#172B4D] text-lg">{document.title}</DialogTitle>
          <DialogDescription className="text-[#5E6C84] text-sm mt-1">
            {document.phase || ""}
          </DialogDescription>
        </DialogHeader>

        <div className="py-4 space-y-4">
          {document.tooltip && (
            <div className="bg-[#DEEBFF] border border-[#B3D4FF] rounded-md p-3">
              <div className="flex gap-2">
                <AlertCircle className="w-5 h-5 text-[#0052CC] flex-shrink-0 mt-0.5" />
                <p className="text-sm text-[#172B4D]">{document.tooltip}</p>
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
            />

            <label
              htmlFor="doc-upload"
              className={`flex items-center justify-center gap-2 w-full px-4 py-3 bg-[#FAFBFC] border-2 border-dashed rounded-md cursor-pointer transition-colors
                ${isPending ? "opacity-60 cursor-not-allowed" : "border-[#DFE1E6] hover:bg-white hover:border-[#0052CC]"}`}
            >
              <Upload className="w-5 h-5 text-[#5E6C84]" />
              <span className="text-sm text-[#172B4D]">
                {file ? file.name : "Оберіть файл"}
              </span>
            </label>

            {file && (
              <div className="mt-2 flex items-center justify-between px-3 py-2 bg-[#E3FCEF] border border-[#57D9A3] rounded-md">
                <p className="text-[#006644] text-sm truncate flex-1">
                  {file.name} ({(file.size / 1024).toFixed(1)} КБ)
                </p>
                <button
                  onClick={() => {
                    if (isPending) return;
                    setFile(null);
                    setError("");
                  }}
                  className="text-[#006644] hover:text-[#004433] ml-2"
                  disabled={isPending}
                >
                  <X className="w-4 h-4" />
                </button>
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
              Підтверджую, що документ відповідає вимогам
            </label>
          </div>

          {(error || uploadMutation.isError) && (
            <div className="bg-[#FFEBE6] border border-[#FF8F73] rounded-md p-3">
              <p className="text-sm text-[#DE350B]">
                {error || "Помилка завантаження"}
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
