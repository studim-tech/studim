import { useParams, useNavigate } from "react-router-dom";
import { ChevronRight, CheckCircle, Loader2 } from "lucide-react";
import { useState } from "react";
import type { DocumentFileResponse } from "../../../shared/api/documents/types";
import { ErrorCard } from "../../../shared/error-card";
import { DocumentTypeInfoCard } from "./document-type-info-card";
import { DocumentFilesCard } from "./document-files-card";
import { DocumentStatusDropdown } from "./document-status-dropdown";
import {
  useDocumentFiles,
  useDocuments,
} from "../../../shared/api/documents";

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
  const docId = Number(documentId) || 0;

  // Fetch all documents to find the one we need
  const {
    data: documentsResponse,
    isLoading: isLoadingDocuments,
    isError: isDocumentsError,
    error: documentsError,
  } = useDocuments();

  // Fetch document files
  const {
    data: filesResponse,
    isLoading: isLoadingFiles,
    isError: isFilesError,
    error: filesError,
    refetch: refetchFiles,
  } = useDocumentFiles(docId);

  const [showSuccessToast, setShowSuccessToast] = useState(false);
  const [toastMessage, setToastMessage] = useState("");

  const showToast = (message: string) => {
    setToastMessage(message);
    setShowSuccessToast(true);
    setTimeout(() => setShowSuccessToast(false), 3000);
  };

  const isLoading = isLoadingFiles || isLoadingDocuments;
  const isError = isFilesError || isDocumentsError;
  const error = filesError || documentsError;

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
      <ErrorCard error={error instanceof Error ? error : null} refetch={refetchFiles} />
    );
  }

  if (!filesResponse || !documentsResponse) {
    return (
      <div className="p-8">
        <p className="text-[#5E6C84]">Документ не знайдено</p>
      </div>
    );
  }

  // Find the document by ID
  const document = documentsResponse.items.find(doc => doc.id === docId);
  
  if (!document) {
    return (
      <div className="p-8">
        <p className="text-[#5E6C84]">Документ не знайдено</p>
      </div>
    );
  }

  // Get data from API
  const files = filesResponse;
  const { state, student, type } = document;
  
  const stageLabel = STAGE_LABELS[type.stage] || type.stage;

  const handleDownloadFile = (file: DocumentFileResponse) => {
    console.log("Downloading file:", file.fileName);
    showToast("Файл завантажено");
  };

  const handleFilesChange = (files: DocumentFileResponse[]) => {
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
              Документи
            </button>
            <ChevronRight className="w-4 h-4 text-[#5E6C84]" />
            <button
              onClick={() => navigate(`/students/${student.id}`)}
              className="text-[#5E6C84] hover:text-[#0052CC] hover:underline"
            >
              {student.firstName} {student.lastName}
            </button>
            <ChevronRight className="w-4 h-4 text-[#5E6C84]" />
            <span className="text-[#172B4D]">{type.name}</span>
          </div>
          <div className="flex items-center gap-4">
            <DocumentStatusDropdown
              documentId={docId}
              currentState={state}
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
                name={type.name}
                code={type.code}
                stage={type.stage}
                description={type.description}
                deadlineAt={type.deadlineAt}
                createdAt={type.createdAt}
                updatedAt={type.updatedAt}
                studentName={`${student.firstName} ${student.lastName}`}
                studentId={student.id}
              />
            </div>

            <div className="space-y-6">
              <DocumentFilesCard
                documentId={docId}
                files={files}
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