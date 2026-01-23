import { ChevronRight, FileText, Download, Eye, Upload, Trash2, Loader2 } from "lucide-react";
import { Card, CardContent, CardHeader, CardTitle } from "../../../shared/card";
import {
  Collapsible,
  CollapsibleContent,
  CollapsibleTrigger,
} from "../../../shared/collapsible";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogDescription,
} from "../../../shared/dialog";
import { useState } from "react";
import { useNavigate } from "react-router-dom";
import { useQueryClient } from "@tanstack/react-query";
import { useUploadFiles, useDeleteFile, documentsApi } from "../../../shared/api/documents";
import type { DocumentFileResponse } from "../../../shared/api/documents/types";

interface DocumentFilesCardProps {
  documentId: number;
  files?: DocumentFileResponse[];
  onFilesChange?: (files: DocumentFileResponse[]) => void;
  onDownload?: (file: DocumentFileResponse) => void;
}

export function DocumentFilesCard({
  documentId,
  files: initialFiles = [],
  onFilesChange,
  onDownload,
}: DocumentFilesCardProps) {
  const navigate = useNavigate();
  const queryClient = useQueryClient();
  const [isOpen, setIsOpen] = useState(true);
  const [selectedFileIndex, setSelectedFileIndex] = useState(0);
  const [isDragging, setIsDragging] = useState(false);
  const [showFilePreview, setShowFilePreview] = useState(false);

  const uploadFilesMutation = useUploadFiles();
  const deleteFileMutation = useDeleteFile();

  const uploadedFiles = initialFiles;

  const handleFileUpload = (event: React.ChangeEvent<HTMLInputElement>) => {
    const files = event.target.files;
    if (!files || files.length === 0) return;

    const filesArray = Array.from(files);
    uploadFilesMutation.mutate(
      { documentId, files: filesArray },
      {
        onSuccess: (response) => {
          onFilesChange?.(response.files);
          setSelectedFileIndex(response.files.length - filesArray.length);
        },
      }
    );

    // Reset input
    event.target.value = "";
  };

  const handleDragOver = (e: React.DragEvent) => {
    e.preventDefault();
    e.stopPropagation();
    setIsDragging(true);
  };

  const handleDragLeave = (e: React.DragEvent) => {
    e.preventDefault();
    e.stopPropagation();
    setIsDragging(false);
  };

  const handleDrop = (e: React.DragEvent) => {
    e.preventDefault();
    e.stopPropagation();
    setIsDragging(false);

    const files = e.dataTransfer.files;
    if (!files || files.length === 0) return;

    const filesArray = Array.from(files);
    uploadFilesMutation.mutate(
      { documentId, files: filesArray },
      {
        onSuccess: (response) => {
          onFilesChange?.(response.files);
          setSelectedFileIndex(response.files.length - filesArray.length);
        },
      }
    );
  };

  const handleDownload = (file: DocumentFileResponse) => {
    window.open(file.downloadUrl, "_blank");
    onDownload?.(file);
  };

  const handleDeleteFile = (fileId: number) => {
    const isLastFile = uploadedFiles.length === 1;
    
    deleteFileMutation.mutate(
      { documentId, fileId },
      {
        onSuccess: async () => {
          // Якщо це був останній файл, документ видалений - перенаправляємо негайно
          if (isLastFile) {
            navigate("/documents");
            return;
          }
          
          // Якщо залишились файли - оновлюємо список і invalidуємо queries
          const updatedFiles = uploadedFiles.filter(f => f.id !== fileId);
          onFilesChange?.(updatedFiles);
          if (selectedFileIndex >= updatedFiles.length) {
            setSelectedFileIndex(Math.max(0, updatedFiles.length - 1));
          }
          
          // Invalidуємо queries щоб оновити дані
          await queryClient.invalidateQueries({
            queryKey: [documentsApi.baseKey, "files", documentId],
          });
          await queryClient.invalidateQueries({
            queryKey: [documentsApi.baseKey],
          });
        },
      }
    );
  };

  const selectedFile = uploadedFiles[selectedFileIndex];

  return (
    <>
      <Collapsible open={isOpen} onOpenChange={setIsOpen}>
        <Card className="bg-white border border-[#DFE1E6]">
          <CollapsibleTrigger asChild>
            <CardHeader className="border-b border-[#DFE1E6] cursor-pointer hover:bg-[#F4F5F7] transition-colors">
              <div className="flex items-center gap-2">
                <ChevronRight
                  className={`w-4 h-4 text-[#5E6C84] transition-transform ${isOpen ? "rotate-90" : ""}`}
                />
                <CardTitle className="text-[#172B4D] text-sm uppercase tracking-wide">
                  Файли та вкладення
                </CardTitle>
              </div>
            </CardHeader>
          </CollapsibleTrigger>
          <CollapsibleContent>
            <CardContent className="pt-6">
              {/* Drag and Drop Area */}
              <div
                className={`p-3 border-2 border-dashed rounded-md mb-2 transition-colors ${
                  isDragging
                    ? "border-[#0052CC] bg-[#DEEBFF]"
                    : "border-[#DFE1E6] bg-[#FAFBFC]"
                }`}
                onDragOver={handleDragOver}
                onDragLeave={handleDragLeave}
                onDrop={handleDrop}
              >
                <label className="flex items-center gap-3 py-1 cursor-pointer">
                  <Upload
                    className={`w-8 h-8 shrink-0 ${isDragging ? "text-[#0052CC]" : "text-[#5E6C84]"}`}
                  />
                  <div className="flex-1">
                    <p
                      className={`text-sm ${isDragging ? "text-[#0052CC]" : "text-[#172B4D]"}`}
                    >
                      Перетягніть файли сюди
                    </p>
                    <p className="text-xs text-[#5E6C84]">
                      Підтримуються: PDF, DOC, DOCX, JPG, PNG
                    </p>
                  </div>
                  <input
                    type="file"
                    multiple
                    onChange={handleFileUpload}
                    className="hidden"
                    accept=".pdf,.doc,.docx,.jpg,.jpeg,.png"
                  />
                </label>
              </div>

              {/* Files List */}
              {uploadedFiles.length > 0 && (
                <div className="space-y-2 mb-4">
                  {uploadedFiles.map((file, index) => {
                    const fileSizeKB = (file.sizeInBytes / 1024).toFixed(0);
                    const fileExtension = file.fileName.split(".").pop()?.toUpperCase() || "FILE";
                    
                    return (
                      <div
                        key={file.id}
                        className={`p-3 border rounded-md transition-colors ${
                          selectedFileIndex === index
                            ? "border-[#0052CC] bg-[#DEEBFF]"
                            : "border-[#DFE1E6] bg-white"
                        }`}
                      >
                        <div className="flex items-center gap-3">
                          <button
                            onClick={() => setSelectedFileIndex(index)}
                            className="flex-1 flex items-center gap-3 text-left"
                          >
                            <FileText
                              className={`w-8 h-8 shrink-0 ${
                                selectedFileIndex === index
                                  ? "text-[#0052CC]"
                                  : "text-[#5E6C84]"
                              }`}
                            />
                            <div className="flex-1 min-w-0">
                              <p
                                className={`text-sm truncate ${
                                  selectedFileIndex === index
                                    ? "text-[#0052CC]"
                                    : "text-[#172B4D]"
                                }`}
                              >
                                {file.fileName}
                              </p>
                              <p className="text-xs text-[#5E6C84]">
                                {fileSizeKB} KB • {fileExtension}
                              </p>
                            </div>
                          </button>
                          <button
                            onClick={() => handleDownload(file)}
                            className="shrink-0 p-2 rounded-md text-[#5E6C84] hover:bg-[#F4F5F7] transition-colors focus:outline-none focus:ring-0"
                            title="Завантажити файл"
                          >
                            <Download className="w-4 h-4" />
                          </button>
                          <button
                            onClick={() => handleDeleteFile(file.id)}
                            disabled={deleteFileMutation.isPending}
                            className="shrink-0 p-2 rounded-md text-[#DE350B] hover:bg-[#FFEBE6] transition-colors focus:outline-none focus:ring-0 disabled:opacity-50"
                            title="Видалити файл"
                          >
                            {deleteFileMutation.isPending ? (
                              <Loader2 className="w-4 h-4 animate-spin" />
                            ) : (
                              <Trash2 className="w-4 h-4" />
                            )}
                          </button>
                        </div>
                      </div>
                    );
                  })}
                </div>
              )}

              {/* Preview */}
              {uploadedFiles.length > 0 && selectedFile && (
                <div className="p-4 border border-[#DFE1E6] bg-[#F4F5F7] rounded-md">
                  <p className="text-xs text-[#5E6C84] mb-2 uppercase tracking-wide">
                    Попередній перегляд
                  </p>
                  <button
                    onClick={() => setShowFilePreview(true)}
                    className="aspect-[3/4] w-full bg-white border border-[#DFE1E6] rounded-md flex items-center justify-center hover:border-[#0052CC] hover:bg-[#DEEBFF] transition-colors"
                  >
                    <div className="text-center">
                      <Eye className="w-8 h-8 text-[#5E6C84] mx-auto mb-2" />
                      <p className="text-xs text-[#172B4D] mb-1">
                        Клікніть для перегляду
                      </p>
                      <p className="text-xs text-[#5E6C84] px-4 truncate">
                        {selectedFile.fileName}
                      </p>
                    </div>
                  </button>
                </div>
              )}

              {/* Upload Status */}
              {uploadFilesMutation.isPending && (
                <div className="flex items-center gap-2 text-sm text-[#0052CC]">
                  <Loader2 className="w-4 h-4 animate-spin" />
                  <span>Завантаження файлів...</span>
                </div>
              )}
              {uploadFilesMutation.isError && (
                <div className="text-sm text-[#DE350B]">
                  Помилка завантаження файлів
                </div>
              )}

              {/* Empty State */}
              {uploadedFiles.length === 0 && (
                <div className="text-center py-6 text-[#5E6C84]">
                  <FileText className="w-12 h-12 mx-auto mb-2 opacity-50" />
                  <p className="text-sm">Файли ще не завантажено</p>
                </div>
              )}
            </CardContent>
          </CollapsibleContent>
        </Card>
      </Collapsible>

      {/* File Preview Modal */}
      {selectedFile && (
        <Dialog open={showFilePreview} onOpenChange={setShowFilePreview}>
          <DialogContent className="max-w-6xl bg-white border border-[#DFE1E6] p-0 h-[80vh]">
            <DialogHeader className="border-b border-[#DFE1E6] px-8 py-3">
              <div>
                <DialogTitle className="text-[#172B4D] mb-1">
                  {selectedFile.fileName}
                </DialogTitle>
                <DialogDescription className="text-xs text-[#5E6C84]">
                  {(selectedFile.sizeInBytes / 1024).toFixed(0)} KB • {selectedFile.contentType}
                </DialogDescription>
              </div>
            </DialogHeader>
            <div className="px-8 py-4 flex-1 overflow-auto">
              <div className="bg-gradient-to-br from-[#F4F5F7] to-[#EBECF0] border-2 border-[#DFE1E6] rounded-lg p-12 flex items-center justify-center min-h-full shadow-inner">
                <div className="text-center">
                  <div className="bg-white rounded-full p-8 inline-block mb-6 shadow-lg">
                    <FileText className="w-32 h-32 text-[#0052CC]" />
                  </div>
                  <p className="text-lg text-[#172B4D] mb-3">
                    Попередній перегляд документа
                  </p>
                  <p className="text-[#5E6C84] max-w-md mx-auto mb-4">
                    {selectedFile.fileName}
                  </p>
                  <a
                    href={selectedFile.downloadUrl}
                    target="_blank"
                    rel="noopener noreferrer"
                    className="inline-flex items-center gap-2 px-4 py-2 bg-[#0052CC] hover:bg-[#0747A6] text-white rounded-md transition-colors"
                  >
                    <Download className="w-4 h-4" />
                    Відкрити файл
                  </a>
                </div>
              </div>
            </div>
          </DialogContent>
        </Dialog>
      )}
    </>
  );
}
