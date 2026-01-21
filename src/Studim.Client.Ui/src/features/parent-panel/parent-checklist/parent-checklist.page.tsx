import {DocumentTypeListItem, useDocumentTypes} from "../../../shared/api/documentTypes";
import {
  DocumentDetailsListItem,
  DocumentState,
  DocumentStateLabels,
  getDocumentStateLabel,
  useDocumentsMe
} from "../../../shared/api/documents";
import { Card, CardContent, CardHeader, CardTitle } from "../../../shared/card";
import { Collapsible, CollapsibleContent, CollapsibleTrigger } from "../../../shared/collapsible";
import {ChevronDown, ChevronUp, Upload} from "lucide-react";
import {useMemo, useState} from "react";
import { Button } from "../../../shared/button";
import { DocumentUploadModal } from "./document-upload.modal";

type StageGroup = {
  stage: string; 
  items: DocumentTypeListItem[];
};

/*
* Possible states of a document
*/
export function documentStateLabel(state?: DocumentState | null) {
  if (!state) 
    return "Не завантажено";
  
  return getDocumentStateLabel(state);
}

const getStatusBadge = (state?: DocumentState | null) => {
  if (!state) {
    return (
      <span className="px-2 py-1 rounded-md text-xs bg-[#F4F5F7] text-[#5E6C84]">
        Не завантажено
      </span>
    );
  }

  const styles: Record<DocumentState, string> = {
    [DocumentState.Uploaded]: "bg-[#DFE1E6] text-[#5E6C84]",
    [DocumentState.Sent]: "bg-[#DEEBFF] text-[#0052CC]",
    [DocumentState.Received]: "bg-[#FFF7D6] text-[#FF991F]",
    [DocumentState.Approved]: "bg-[#E3FCEF] text-[#006644]",
    [DocumentState.Rejected]: "bg-[#FFEBE6] text-[#DE350B]",
  };

  return (
      <span className={`px-2 py-1 rounded-md text-xs ${styles[state]}`}>
      {documentStateLabel(state)}
    </span>
  );
};

/*
* Groups document types by their stage
*/
function groupDocumentTypesByStage(items: DocumentTypeListItem[]): StageGroup[] {
  const map = new Map<string, DocumentTypeListItem[]>();

  for (const item of items) {
    const bucket = map.get(item.stage);
    
    if (bucket) 
      bucket.push(item);
    
    else map.set(item.stage, [item]);
  }
  
  return Array.from(map.entries())
      .sort(([a], [b]) => a.localeCompare(b))
      .map(([stage, items]) => ({ stage, items }));
}

/*
* Indexes documents by their type ID, keeping only the most recently updated document for each type
*/
function groupDocumentsByTypeId(docs: DocumentDetailsListItem[]) {
  const map = new Map<number, DocumentDetailsListItem>();

  for (const d of docs) {
    const typeId = d.type?.id;
    if (!typeId) 
      continue;

    const prev = map.get(typeId);
    if (!prev) {
      map.set(typeId, d);
      continue;
    }

    const prevTs = Date.parse(prev.updatedAt ?? prev.createdAt);
    const curTs = Date.parse(d.updatedAt ?? d.createdAt);
    
    if (curTs > prevTs) 
      map.set(typeId, d);
    }

  return map;
}


export function ParentChecklistPage() {
  const [openStages, setOpenStages] = useState<string[]>([]);
  const [uploadModalOpen, setUploadModalOpen] = useState(false);
  const [selectedDocumentType, setSelectedDocumentType] = useState<DocumentTypeListItem | null>(null);

  const {
    data: documentTypes,
    isError: documentTypesError,
    error: documentTypesErrorData,
    refetch: refetchDocumentTypes
  } = useDocumentTypes();
  
  const {
    data: documents,
    isError: documentsError,
    error: documentsErrorData,
    refetch: refetchDocuments
  } = useDocumentsMe();

  const groupedTypes = useMemo(
      () => groupDocumentTypesByStage(documentTypes?.items ?? []),
      [documentTypes?.items]
  );

  const groupedDocuments = useMemo(
      () => groupDocumentsByTypeId(documents ?? []),
      [documents]
  );

  const toggleStage = (stage: string) => {
    setOpenStages((prev) =>
        prev.includes(stage) ? prev.filter((s) => s !== stage) 
                             : [...prev, stage]
    );
  };

  const openUploadModal = (t: DocumentTypeListItem) => {
    setSelectedDocumentType(t);
    setUploadModalOpen(true);
  };
  
  return (
    <div className="p-4 md:p-6 max-w-7xl mx-auto">
      <div className="mb-6">
        <h1 className="text-2xl text-[#172B4D] mb-1">Мій чекліст</h1>
        <p className="text-sm text-[#5E6C84]">
          Завантажуйте документи та відстежуйте прогрес на кожному етапі
        </p>
      </div>

      <div className="space-y-4">
        {groupedTypes.map((g) => {
          const isOpen = openStages.includes(g.stage);
          const uploaded = g.items.filter((t) => groupedDocuments.has(t.id)).length;
          const total = g.items.length;
          
          return (
            <Card key={g.stage} className="bg-white border-[#DFE1E6]">
              <Collapsible open={isOpen} onOpenChange={() => toggleStage(g.stage)}>
                <CollapsibleTrigger asChild>
                  <CardHeader className="cursor-pointer hover:bg-[#F4F5F7] transition-colors pb-4">
                    <div className="flex items-center justify-between">
                      <CardTitle className="text-base text-[#172B4D] flex items-center gap-2">
                        {g.stage}
                        <span className="text-xs text-[#5E6C84] px-2 py-0.5 bg-[#F4F5F7] rounded-md">
                          {uploaded} / {total} документів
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
                      {g.items.map((t) => {
                        const doc = groupedDocuments.get(t.id);
                        const files = doc?.files ?? [];

                        return (
                          <div
                            key={t.id}
                            className="p-4 border rounded-md border-[#DFE1E6] bg-[#FAFBFC]"
                          >
                            <div className="flex items-start justify-between gap-4">
                              <div className="flex-1">
                                <h4 className="text-sm text-[#172B4D]">{t.name}</h4>
                                {t.description && (
                                  <p className="text-xs text-[#5E6C84] mt-1">
                                    {t.description}
                                  </p>
                                )}
                                {(files && files.length > 0) ? (
                                    <div className="mt-2 space-y-1">
                                        {files.map((file, index) => (
                                            <a
                                              key={index}
                                              href={file.downloadUrl}
                                              target="_blank"
                                              rel="noopener noreferrer"
                                              className="text-xs text-[#0052CC] hover:text-[#0747A6] hover:underline flex items-center gap-1"
                                            >
                                              {file.fileName}
                                            </a>
                                        ))}
                                    </div>
                                ) : (
                                    <p className="text-xs text-[#5E6C84] mt-2">
                                        Файли не завантажені
                                    </p>
                                )}
                              </div>

                              <div className="flex flex-col items-end gap-2">
                                <div className="flex flex-col items-end gap-2">
                                  {doc ? (
                                      getStatusBadge(doc.state)
                                  ) : (
                                    <Button
                                        size="sm"
                                        onClick={() => openUploadModal(t)}
                                        className="bg-[#0052CC] hover:bg-[#0747A6] text-white"
                                    >
                                      <Upload className="w-4 h-4 mr-1" />
                                      Завантажити
                                    </Button>
                                  )}

                                  {doc?.state === DocumentState.Rejected && (
                                    <Button
                                        size="sm"
                                        onClick={() => openUploadModal(t)}
                                        className="bg-[#0052CC] hover:bg-[#0747A6] text-white"
                                    >
                                      <Upload className="w-4 h-4 mr-1" />
                                      Перезавантажити
                                    </Button>
                                  )}
                                </div>
                              </div>
                            </div>
                          </div>
                        );
                      })}
                    </div>
                  </CardContent>
                </CollapsibleContent>
              </Collapsible>
            </Card>
          );
        })}
      </div>

      <DocumentUploadModal
        open={uploadModalOpen}
        onClose={() => {
          setUploadModalOpen(false);
          setSelectedDocumentType(null);
        }}
        documentType={selectedDocumentType}
      />
    </div>
  );
}