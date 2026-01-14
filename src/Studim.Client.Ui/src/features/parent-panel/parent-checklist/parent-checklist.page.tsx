import { useEffect, useMemo, useState } from "react";
import {
  Calendar,
  AlertTriangle,
  Upload,
  ChevronDown,
  ChevronUp,
  Info,
  FileCheck,
  Loader2,
} from "lucide-react";
import { Button } from "../../../shared/button";
import { Card, CardContent, CardHeader, CardTitle } from "../../../shared/card";
import {
  Collapsible,
  CollapsibleContent,
  CollapsibleTrigger,
} from "../../../shared/collapsible";
import {
  Tooltip,
  TooltipContent,
  TooltipProvider,
  TooltipTrigger,
} from "../../../shared/tooltip";
import { DocumentUploadModal } from "./document-upload-modal";
import { useMyDocumentTypes, type DocumentTypeMeResponse } from "../../../shared/api/documents";
import { ErrorCard } from "../../../shared/error-card";

type DocumentStatus =
  | "Потрібно"
  | "Завантажено"
  | "Надіслано"
  | "Отримано"
  | "Прийнято"
  | "Відхилено"
  | "Невірний період";

type ParentDocument = {
  id: string; 
  title: string;
  tooltip?: string;
  requirement?: string;
  phase: string;
  status: DocumentStatus;
  deadline?: string | null;
  rejectionReason?: string | null;
  fileName?: string | null;
  uploadedDate?: string | null;
  lastAction?: string | null;

  backend: {
    typeId: number;
    code: string;
  };
};

type UploadTarget = {
  typeId: number;
  title: string;
  phase?: string;
  tooltip?: string;
};

const STAGE_TO_PHASE: Record<string, { key: string; name: string }> = {
  application: { key: "Підготовка", name: "Підготовка" },
  enrollment: { key: "Зачислення", name: "Зачислення" },
  relocation: { key: "Нострифікація", name: "Нострифікація" },
  legalization: { key: "Побут", name: "Побут (ВНЖ)" },
};

const PHASES_ORDER = [
  { name: "Підготовка", key: "Підготовка" },
  { name: "Зачислення", key: "Зачислення" },
  { name: "Нострифікація", key: "Нострифікація" },
  { name: "Побут (ВНЖ)", key: "Побут" },
  { name: "Інше", key: "Інше" },
];

function mapBackendStateToStatus(state: number | undefined | null): DocumentStatus {
  if (state === undefined || state === null) return "Завантажено";

  switch (state) {
    case 0:
      return "Потрібно";
    case 1:
      return "Завантажено";
    case 2:
      return "Надіслано";
    case 3:
      return "Прийнято";
    case 4:
      return "Відхилено";
    default:
      return "Завантажено";
  }
}

function mapDocTypeToParentDocument(dto: DocumentTypeMeResponse): ParentDocument {
  const phaseInfo = STAGE_TO_PHASE[dto.stage] ?? { key: "Інше", name: "Інше" };

  const hasDocument = Boolean(dto.document);
  const status: DocumentStatus = hasDocument
    ? mapBackendStateToStatus(dto.document?.state)
    : "Потрібно";

  const firstFile = dto.document?.files?.[0];

  return {
    id: String(dto.id),
    title: dto.name,
    tooltip: dto.description || undefined,
    requirement: dto.description || undefined,
    phase: phaseInfo.key,
    status,
    deadline: dto.deadlineAt ?? null,
    rejectionReason: null, 
    fileName: firstFile?.fileName ?? null,
    uploadedDate: firstFile?.createdAt
      ? new Date(firstFile.createdAt).toLocaleDateString("uk-UA")
      : null,
    lastAction: dto.document?.updatedAt
      ? `${new Date(dto.document.updatedAt).toLocaleDateString("uk-UA")} - Оновлено`
      : null,
    backend: {
      typeId: dto.id,
      code: dto.code,
    },
  };
}

export function ParentChecklistPage() {
  const [openPhases, setOpenPhases] = useState<string[]>(["Етап 1"]);
  const [uploadModalOpen, setUploadModalOpen] = useState(false);
  const [selectedDocument, setSelectedDocument] = useState<UploadTarget | null>(null);

  const [documents, setDocuments] = useState<ParentDocument[]>([]);

  const { data, isLoading, isFetching, isError, error, refetch } = useMyDocumentTypes();

  const mappedDocuments = useMemo(() => {
    return (data ?? []).map(mapDocTypeToParentDocument);
  }, [data]);

  useEffect(() => {
    setDocuments(mappedDocuments);
  }, [mappedDocuments]);

  const togglePhase = (phase: string) => {
    setOpenPhases((prev) =>
      prev.includes(phase) ? prev.filter((p) => p !== phase) : [...prev, phase]
    );
  };

  const openUploadModal = (doc: ParentDocument) => {
    setSelectedDocument({
      typeId: doc.backend.typeId,
      title: doc.title,
      phase: doc.phase,
      tooltip: doc.tooltip,
    });
  setUploadModalOpen(true);
};


  const getStatusBadge = (status: DocumentStatus) => {
    const styles: Record<DocumentStatus, string> = {
      "Потрібно": "bg-[#F4F5F7] text-[#5E6C84]",
      "Завантажено": "bg-[#DFE1E6] text-[#5E6C84]",
      "Надіслано": "bg-[#DEEBFF] text-[#0052CC]",
      "Отримано": "bg-[#FFF7D6] text-[#FF991F]",
      "Прийнято": "bg-[#E3FCEF] text-[#006644]",
      "Відхилено": "bg-[#FFEBE6] text-[#DE350B]",
      "Невірний період": "bg-[#FFF7E6] text-[#FF8B00]",
    };

    return (
      <span className={`px-2 py-1 rounded-md text-xs ${styles[status]}`}>
        {status}
      </span>
    );
  };

  // Loading / Error
  if (isLoading) {
    return (
      <div className="p-6 flex items-center justify-center min-h-[400px]">
        <div className="flex flex-col items-center gap-3">
          <Loader2 className="w-8 h-8 animate-spin text-[#0052CC]" />
          <p className="text-[#5E6C84] text-sm">Завантаження чекліста...</p>
        </div>
      </div>
    );
  }

  if (isError) {
    return (
      <ErrorCard
        error={error instanceof Error ? error : null}
        refetch={refetch}
      />
    );
  }

  const phasesToRender = PHASES_ORDER.filter((p) =>
    documents.some((d) => d.phase === p.key)
  );

  return (
    <div className="p-4 md:p-6 max-w-7xl mx-auto">
      {/* Page Title */}
      <div className="mb-6">
        <h1 className="text-2xl text-[#172B4D] mb-1">Мій чекліст</h1>
        <p className="text-sm text-[#5E6C84]">
          Завантажуйте документи та відстежуйте прогрес на кожному етапі
        </p>
      </div>

      {/* Subtle fetching indicator */}
      {isFetching && (
        <div className="mb-3 text-sm text-gray-500 animate-pulse">
          Оновлення...
        </div>
      )}

      {/* Document Phases */}
      <div className="space-y-4">
        {phasesToRender.map((phase) => {
          const phaseDocs = documents.filter((doc) => doc.phase === phase.key);
          const sentDocs = phaseDocs.filter((doc) => doc.status !== "Потрібно").length;
          const isOpen = openPhases.includes(phase.key);

          return (
            <Card key={phase.key} className="bg-white border-[#DFE1E6]">
              <Collapsible open={isOpen} onOpenChange={() => togglePhase(phase.key)}>
                <CollapsibleTrigger asChild>
                  <CardHeader className="cursor-pointer hover:bg-[#F4F5F7] transition-colors pb-4">
                    <div className="flex items-center justify-between">
                      <CardTitle className="text-base text-[#172B4D] flex items-center gap-2">
                        {phase.name}
                        <span className="text-xs text-[#5E6C84] px-2 py-0.5 bg-[#F4F5F7] rounded-md">
                          {sentDocs} / {phaseDocs.length} документів
                        </span>
                      </CardTitle>
                      {isOpen ? (
                        <ChevronUp className="w-5 h-5 text-[#5E6C84]" />
                      ) : (
                        <ChevronDown className="w-5 h-5 text-[#5E6C84]" />
                      )}
                    </div>
                  </CardHeader>
                </CollapsibleTrigger>

                <CollapsibleContent>
                  <CardContent className="pt-0">
                    <div className="grid grid-cols-1 md:grid-cols-2 gap-3">
                      {phaseDocs.map((doc) => (
                        <div
                          key={doc.id}
                          className={`p-4 border rounded-md ${
                            doc.status === "Відхилено"
                              ? "border-[#FF8F73] bg-[#FFEBE6]"
                              : doc.status === "Невірний період"
                              ? "border-[#FFAB00] bg-[#FFF7E6]"
                              : "border-[#DFE1E6] bg-[#FAFBFC]"
                          }`}
                        >
                          <div className="flex items-start justify-between gap-4">
                            <div className="flex-1">
                              <div className="flex items-center gap-2 mb-1">
                                <h4 className="text-sm text-[#172B4D]">{doc.title}</h4>
                                {doc.tooltip && (
                                  <TooltipProvider>
                                    <Tooltip>
                                      <TooltipTrigger asChild>
                                        <button className="text-[#5E6C84] hover:text-[#0052CC]">
                                          <Info className="w-4 h-4" />
                                        </button>
                                      </TooltipTrigger>
                                      <TooltipContent className="max-w-xs bg-[#172B4D] text-white">
                                        <p className="text-xs">{doc.tooltip}</p>
                                      </TooltipContent>
                                    </Tooltip>
                                  </TooltipProvider>
                                )}
                              </div>

                              {doc.requirement && (
                                <p className="text-xs text-[#5E6C84] mb-2">{doc.requirement}</p>
                              )}

                              {doc.deadline && (
                                <p className="text-xs text-[#FF8B00] flex items-center gap-1">
                                  <Calendar className="w-3 h-3" />
                                  Дедлайн: {new Date(doc.deadline).toLocaleDateString("uk-UA")}
                                </p>
                              )}

                              {doc.rejectionReason && (
                                <p className="text-xs text-[#DE350B] mt-2 flex items-start gap-1">
                                  <AlertTriangle className="w-3 h-3 flex-shrink-0 mt-0.5" />
                                  <span>{doc.rejectionReason}</span>
                                </p>
                              )}

                              {doc.fileName && (
                                <p className="text-xs text-[#00875A] mt-2 flex items-center gap-1">
                                  <FileCheck className="w-3 h-3" />
                                  {doc.fileName}
                                </p>
                              )}
                            </div>

                            <div className="flex flex-col items-end gap-2">
                              {doc.status !== "Потрібно" ? (
                                getStatusBadge(doc.status)
                              ) : (
                                <Button
                                  size="sm"
                                  onClick={() => openUploadModal(doc)}
                                  className="bg-[#0052CC] hover:bg-[#0747A6] text-white"
                                >
                                  <Upload className="w-4 h-4 mr-1" />
                                  Завантажити
                                </Button>
                              )}

                              {doc.status === "Відхилено" && (
                                <Button
                                  size="sm"
                                  onClick={() => openUploadModal(doc)}
                                  className="bg-[#0052CC] hover:bg-[#0747A6] text-white"
                                >
                                  <Upload className="w-4 h-4 mr-1" />
                                  Перезавантажити
                                </Button>
                              )}
                            </div>
                          </div>
                        </div>
                      ))}
                    </div>

                    {/* Helper notes */}
                    {phase.key === "Нострифікація" && (
                      <div className="mt-4 p-3 bg-[#DEEBFF] border border-[#B3D4FF] rounded-md">
                        <p className="text-xs text-[#172B4D]">
                          <strong>Важливо:</strong> Атестат і додаток повинні мати підпис директора школи та апостиль МОН України (Київ)
                        </p>
                      </div>
                    )}
                    {phase.key === "Побут" && (
                      <div className="mt-4 p-3 bg-[#FFF7E6] border border-[#FFAB00] rounded-md">
                        <p className="text-xs text-[#172B4D]">
                          <strong>Дедлайн:</strong> Повний пакет документів має бути в офісі до 25 серпня
                        </p>
                      </div>
                    )}
                  </CardContent>
                </CollapsibleContent>
              </Collapsible>
            </Card>
          );
        })}
      </div>

      {/* Info note */}
      <div className="mt-6 p-4 bg-[#DEEBFF] border border-[#B3D4FF] rounded-md">
        <div className="flex gap-3">
          <Info className="w-5 h-5 text-[#0052CC] flex-shrink-0" />
          <div className="text-sm text-[#172B4D]">
            <p className="mb-2">
              Деякі документи оформлюються офісом і не потребують вашої участі.
            </p>
            <p>
              Якщо у вас є питання щодо будь-якого документа, зверніться до свого куратора через розділ "Профіль".
            </p>
          </div>
        </div>
      </div>

      <DocumentUploadModal
        open={uploadModalOpen}
        onClose={() => setUploadModalOpen(false)}
        document={selectedDocument}
      />
    </div>
  );
}
