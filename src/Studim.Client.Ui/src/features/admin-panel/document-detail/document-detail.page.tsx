import { useParams, useNavigate } from "react-router-dom";
import { ChevronRight, CheckCircle, Loader2 } from "lucide-react";
import { useState } from "react";
import { useDocumentType, DocumentState } from "../../../shared/api/documents";
import { ErrorCard } from "../../../shared/error-card";
import { DocumentTypeInfoCard } from "./document-type-info-card";
import { DocumentHistoryCard } from "./document-history-card";
import { DocumentFilesCard } from "./document-files-card";
import { DocumentStatusDropdown } from "./document-status-dropdown";

// Stage labels mapping
const STAGE_LABELS: Record<string, string> = {
  application: "Підготовка",
  enrollment: "Зачислення",
  relocation: "Нострифікація",
  legalization: "Побут (ВНЖ)",
  archive: "Архів",
};

export function DocumentDetailPage() {
  const { documentId } = useParams<{ documentId: string }>();
  const navigate = useNavigate();

  // Fetch document type from API
  const {
    data: documentType,
    isLoading,
    isError,
    error,
    refetch,
  } = useDocumentType(Number(documentId) || 0);

  const [showSuccessToast, setShowSuccessToast] = useState(false);
  const [toastMessage, setToastMessage] = useState("");

  const showToast = (message: string) => {
    setToastMessage(message);
    setShowSuccessToast(true);
    setTimeout(() => setShowSuccessToast(false), 3000);
  };

  // Loading state
  if (isLoading) {
    return (
      <div className="flex-1 bg-[#F4F5F7] flex items-center justify-center min-h-[400px]">
        <div className="flex flex-col items-center gap-3">
          <Loader2 className="w-8 h-8 animate-spin text-[#0052CC]" />
          <p className="text-[#5E6C84] text-sm">Завантаження документа...</p>
        </div>
      </div>
    );
  }

  // Error state
  if (isError) {
    return (
      <ErrorCard error={error instanceof Error ? error : null} refetch={refetch} />
    );
  }

  if (!documentType) {
    return (
      <div className="p-8">
        <p className="text-[#5E6C84]">Тип документа не знайдено</p>
      </div>
    );
  }

  const stageLabel = STAGE_LABELS[documentType.stage] || documentType.stage;

  const handleSaveDocumentType = (data: {
    name: string;
    description: string;
    stage: string;
  }) => {
    console.log("Document type updated:", data);
    showToast("Інформацію про тип документа оновлено");
  };

  const handleDownloadFile = (file: { name: string }) => {
    console.log("Downloading file:", file.name);
    showToast("Файл завантажено");
  };

  const handleFilesChange = (files: Array<{ name: string }>) => {
    console.log("Files changed:", files.length);
    if (files.length > 0) {
      showToast(`${files.length} файл(ів) завантажено`);
    }
  };

  return (
    <div className="flex-1 bg-[#F4F5F7]">
      {/* Breadcrumbs */}
      <div className="bg-white border-b border-[#DFE1E6] px-8 py-4">
        <div className="flex items-center justify-between">
          <div className="flex items-center gap-2 text-sm">
            <button
              onClick={() => navigate("/documents")}
              className="text-[#5E6C84] hover:text-[#0052CC] hover:underline"
            >
              Типи документів
            </button>
            <ChevronRight className="w-4 h-4 text-[#5E6C84]" />
            <span className="text-[#172B4D]">{documentType.name}</span>
          </div>
          <div className="flex items-center gap-4">
            <DocumentStatusDropdown
              documentId={Number(documentId) || 0}
              currentState={DocumentState.Pending}
            />
          </div>
        </div>
      </div>

      {/* Main Content */}
      <div className="px-8 py-6">
        <div className="max-w-7xl mx-auto">
          <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
            {/* Left Column - 2/3 width */}
            <div className="lg:col-span-2 space-y-6">
              <DocumentTypeInfoCard
                name={documentType.name}
                code={documentType.code}
                stage={documentType.stage}
                description={documentType.description}
                deadlineAt={documentType.deadlineAt}
                createdAt={documentType.createdAt}
                updatedAt={documentType.updatedAt}
                onSave={handleSaveDocumentType}
              />

              <DocumentHistoryCard />
            </div>

            {/* Right Column - 1/3 width */}
            <div className="space-y-6">
              <DocumentFilesCard
                onFilesChange={handleFilesChange}
                onDownload={handleDownloadFile}
              />
            </div>
          </div>
        </div>
      </div>

      {/* Success Toast */}
      {showSuccessToast && (
        <div className="fixed bottom-8 right-8 bg-[#36B37E] text-white px-6 py-3 shadow-lg border border-[#00875A] z-50 flex items-center gap-3">
          <CheckCircle className="w-5 h-5" />
          <span className="text-sm">{toastMessage}</span>
        </div>
      )}
    </div>
  );
}