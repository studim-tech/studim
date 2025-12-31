import { useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import {
  ChevronRight,
  ChevronDown,
  FileText,
  Download,
  Eye,
  CheckCircle,
  XCircle,
  User,
  Calendar,
  Clock,
  Building,
  MapPin,
  Pencil,
  Edit,
  Save,
  X,
  Upload,
} from "lucide-react";
import { Button } from "../../../shared/button";
import {
  Card,
  CardContent,
  CardHeader,
  CardTitle,
} from "../../../shared/card";
import { StatusBadge } from "../../../shared/status-badge";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "../../../shared/select";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogFooter,
  DialogDescription,
} from "../../../shared/dialog";
import {
  Collapsible,
  CollapsibleContent,
  CollapsibleTrigger,
} from "../../../shared/collapsible";
import { Input } from "../../../shared/input";
import { Label } from "../../../shared/label";
import type { DocumentStatus } from "../../../shared/api/mockData";
import {
  students,
  documents,
  getDaysUntil,
} from "../../../shared/api/mockData";

export function DocumentDetailPage() {
  const { documentId } = useParams<{ documentId: string }>();
  const navigate = useNavigate();
  
  const doc = documents.find((d) => d.id === documentId);
  const student = doc
    ? students.find((s) => s.id === doc.studentId)
    : undefined;

  const [status, setStatus] = useState<DocumentStatus>(
    doc?.status || "Planned",
  );
  const [showDeclineModal, setShowDeclineModal] =
    useState(false);
  const [declineReason, setDeclineReason] = useState("");
  const [showSuccessToast, setShowSuccessToast] =
    useState(false);
  const [toastMessage, setToastMessage] = useState("");
  
  // Edit state
  const [isEditingInfo, setIsEditingInfo] = useState(false);
  const [editFormData, setEditFormData] = useState({
    type: "",
    expiryDate: "",
    curator: "",
  });
  
  // Collapsible states
  const [isDocInfoOpen, setIsDocInfoOpen] = useState(true);
  const [isHistoryOpen, setIsHistoryOpen] = useState(true);
  const [isFilesOpen, setIsFilesOpen] = useState(true);
  const [selectedFileIndex, setSelectedFileIndex] = useState(0);
  const [isDragging, setIsDragging] = useState(false);
  const [showFilePreview, setShowFilePreview] = useState(false);
  const [uploadedFiles, setUploadedFiles] = useState([
    {
      id: 1,
      name: `${doc?.type || "Document"}.pdf`,
      size: "245 KB",
      type: "PDF",
      uploadDate: "2024-11-15",
    },
    {
      id: 2,
      name: `${doc?.type || "Document"}_copy.pdf`,
      size: "198 KB",
      type: "PDF",
      uploadDate: "2024-11-10",
    },
    {
      id: 3,
      name: "Додаткові документи.pdf",
      size: "512 KB",
      type: "PDF",
      uploadDate: "2024-11-08",
    },
  ]);

  const [history] = useState([
    {
      date: "2024-11-01",
      time: "14:23",
      action: "Документ створено",
      user: "Anna Petrenko",
      oldStatus: null,
      newStatus: "Planned" as DocumentStatus,
    },
    {
      date: "2024-11-05",
      time: "09:15",
      action: "Статус змінено",
      user: "Система",
      oldStatus: "Planned" as DocumentStatus,
      newStatus: "In process" as DocumentStatus,
    },
    {
      date: "2024-11-08",
      time: "16:42",
      action: "Статус змінено",
      user: "Viktor Kovalchuk",
      oldStatus: "In process" as DocumentStatus,
      newStatus: "Submitted" as DocumentStatus,
    },
  ]);

  if (!doc || !student) {
    return (
      <div className="p-8">
        <p className="text-[#5E6C84]">Document not found</p>
      </div>
    );
  }

  const daysLeft = getDaysUntil(doc.expiryDate);
  const statuses: DocumentStatus[] = [
    "Planned",
    "In process",
    "Submitted",
    "Accepted",
    "Rejected",
  ];

  const handleApprove = () => {
    setStatus("Accepted");
    setToastMessage("Document approved successfully");
    setShowSuccessToast(true);
    setTimeout(() => setShowSuccessToast(false), 3000);
  };

  const handleDecline = () => {
    if (!declineReason.trim()) return;
    setStatus("Rejected");
    setToastMessage("Document declined");
    setShowSuccessToast(true);
    setTimeout(() => setShowSuccessToast(false), 3000);
    setShowDeclineModal(false);
    setDeclineReason("");
  };

  const handleStatusChange = (newStatus: DocumentStatus) => {
    setStatus(newStatus);
    setToastMessage(`Status changed to ${newStatus}`);
    setShowSuccessToast(true);
    setTimeout(() => setShowSuccessToast(false), 3000);
  };

  const handleEditDocument = () => {
    console.log("Document updated:", {
      type: editFormData.type,
      expiryDate: editFormData.expiryDate,
      curator: editFormData.curator,
    });
    setToastMessage("Document information updated successfully");
    setShowSuccessToast(true);
    setTimeout(() => setShowSuccessToast(false), 3000);
    setIsEditingInfo(false);
  };

  const openEditModal = () => {
    setEditFormData({
      type: doc?.type || "",
      expiryDate: doc?.expiryDate || "",
      curator: student?.curator || "",
    });
    setIsEditingInfo(true);
  };

  const curators = Array.from(new Set(students.map((s) => s.curator)));
  const docTypes = [
    "Student Confirmation",
    "Criminal Record",
    "Insurance",
    "Residence Card",
    "Passport",
    "Study Visa",
    "Medical Certificate",
  ];

  const handleFileUpload = (event: React.ChangeEvent<HTMLInputElement>) => {
    const files = event.target.files;
    if (!files || files.length === 0) return;

    const newFiles = Array.from(files).map((file, index) => ({
      id: uploadedFiles.length + index + 1,
      name: file.name,
      size: `${(file.size / 1024).toFixed(0)} KB`,
      type: file.name.split('.').pop()?.toUpperCase() || "FILE",
      uploadDate: new Date().toISOString().split('T')[0],
    }));

    setUploadedFiles([...uploadedFiles, ...newFiles]);
    setSelectedFileIndex(uploadedFiles.length); // Select first newly uploaded file
    setToastMessage(`${newFiles.length} файл(ів) успішно завантажено`);
    setShowSuccessToast(true);
    setTimeout(() => setShowSuccessToast(false), 3000);
    
    // Reset input
    event.target.value = '';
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

    const newFiles = Array.from(files).map((file, index) => ({
      id: uploadedFiles.length + index + 1,
      name: file.name,
      size: `${(file.size / 1024).toFixed(0)} KB`,
      type: file.name.split('.').pop()?.toUpperCase() || "FILE",
      uploadDate: new Date().toISOString().split('T')[0],
    }));

    setUploadedFiles([...uploadedFiles, ...newFiles]);
    setSelectedFileIndex(uploadedFiles.length);
    setToastMessage(`${newFiles.length} файл(ів) успішно завантажено`);
    setShowSuccessToast(true);
    setTimeout(() => setShowSuccessToast(false), 3000);
  };

  return (
    <div className="flex-1 bg-[#F4F5F7]">
      {/* Breadcrumbs */}
      <div className="bg-white border-b border-[#DFE1E6] px-8 py-4">
        <div className="flex items-center justify-between">
          <div className="flex items-center gap-2 text-sm">
            <button
              onClick={() => navigate('/documents')}
              className="text-[#5E6C84] hover:text-[#0052CC] hover:underline"
            >
              Документи
            </button>
            <ChevronRight className="w-4 h-4 text-[#5E6C84]" />
            <span className="text-[#172B4D]">
              {doc.type}
            </span>
          </div>
          <Select value={status} onValueChange={handleStatusChange}>
            <SelectTrigger className="w-auto border-none bg-transparent p-0 h-auto hover:bg-transparent focus:ring-0">
              <StatusBadge status={status} size="sm" />
            </SelectTrigger>
            <SelectContent>
              {statuses.map((s) => (
                <SelectItem key={s} value={s}>
                  {s}
                </SelectItem>
              ))}
            </SelectContent>
          </Select>
        </div>
      </div>

      {/* Main Content */}
      <div className="px-8 py-6">
        <div className="max-w-7xl mx-auto">
          <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
            {/* Left Column - 2/3 width */}
            <div className="lg:col-span-2 space-y-6">
              {/* Document Information */}
              <Collapsible open={isDocInfoOpen} onOpenChange={setIsDocInfoOpen}>
                <Card className="bg-white border border-[#DFE1E6]">
                  <CollapsibleTrigger asChild>
                    <CardHeader className="border-b border-[#DFE1E6] cursor-pointer hover:bg-[#F4F5F7] transition-colors">
                      <div className="flex items-center justify-between">
                        <div className="flex items-center gap-2">
                          <ChevronRight className={`w-4 h-4 text-[#5E6C84] transition-transform ${isDocInfoOpen ? 'rotate-90' : ''}`} />
                          <CardTitle className="text-[#172B4D] text-sm uppercase tracking-wide">
                            Інформація про документ
                          </CardTitle>
                        </div>
                        {!isEditingInfo && (
                          <Button
                            variant="outline"
                            size="sm"
                            onClick={(e) => {
                              e.stopPropagation();
                              openEditModal();
                            }}
                            className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7] text-xs"
                          >
                            <Edit className="w-4 h-4 mr-2" />
                            Редагувати
                          </Button>
                        )}
                      </div>
                    </CardHeader>
                  </CollapsibleTrigger>
                  <CollapsibleContent>
                    <CardContent className="pt-6">
                      {!isEditingInfo ? (
                        <>
                          <div className="grid grid-cols-2 gap-6">
                            <div>
                              <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                                Студент
                              </p>
                              <button
                                onClick={() =>
                                  navigate(`/students/${student.id}`)
                                }
                                className="text-sm text-[#0052CC] hover:text-[#0747A6] hover:underline"
                              >
                                {student.name}
                              </button>
                            </div>
                            <div>
                              <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                                Тип документа
                              </p>
                              <p className="text-sm text-[#172B4D]">
                                {doc.type}
                              </p>
                            </div>
                            <div>
                              <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                                Куратор
                              </p>
                              <p className="text-sm text-[#172B4D]">
                                {student.curator}
                              </p>
                            </div>
                            <div>
                              <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                                Дата закінчення
                              </p>
                              <div className="flex items-center gap-2 text-sm text-[#172B4D]">
                                <Calendar className="w-4 h-4 text-[#5E6C84]" />
                                {doc.expiryDate}
                              </div>
                            </div>
                            <div>
                              <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                                Залишилось днів
                              </p>
                              <span
                                className={`inline-flex items-center px-2 py-1 rounded-md text-xs uppercase tracking-wide border ${
                                  daysLeft < 0
                                    ? "bg-[#FFEBE6] text-[#DE350B] border-[#FF8F73]"
                                    : daysLeft < 7
                                      ? "bg-[#FFEBE6] text-[#DE350B] border-[#FF8F73]"
                                      : daysLeft < 14
                                        ? "bg-[#FFF7D6] text-[#FF991F] border-[#FFAB00]"
                                        : "bg-[#E3FCEF] text-[#006644] border-[#57D9A3]"
                                }`}
                              >
                                {daysLeft < 0
                                  ? "Прострочено"
                                  : `${daysLeft} днів`}
                              </span>
                            </div>
                          </div>
                          {doc.notes && (
                            <div className="pt-6 border-t border-[#DFE1E6] mt-6">
                              <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                                Примітки
                              </p>
                              <p className="text-sm text-[#172B4D]">
                                {doc.notes}
                              </p>
                            </div>
                          )}
                        </>
                      ) : (
                        <>
                          <div className="grid grid-cols-2 gap-6">
                            <div>
                              <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                                Студент
                              </Label>
                              <div className="text-sm text-[#5E6C84] py-2">
                                {student.name} (Фіксовано)
                              </div>
                            </div>
                            <div>
                              <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                                Тип документа
                              </Label>
                              <Select
                                value={editFormData.type}
                                onValueChange={(value) =>
                                  setEditFormData({ ...editFormData, type: value })
                                }
                              >
                                <SelectTrigger className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] focus:bg-white focus:border-[#0052CC]">
                                  <SelectValue />
                                </SelectTrigger>
                                <SelectContent>
                                  {docTypes.map((type) => (
                                    <SelectItem key={type} value={type}>
                                      {type}
                                    </SelectItem>
                                  ))}
                                </SelectContent>
                              </Select>
                            </div>
                            <div>
                              <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                                Куратор
                              </Label>
                              <Select
                                value={editFormData.curator}
                                onValueChange={(value) =>
                                  setEditFormData({ ...editFormData, curator: value })
                                }
                              >
                                <SelectTrigger className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] focus:bg-white focus:border-[#0052CC]">
                                  <SelectValue />
                                </SelectTrigger>
                                <SelectContent>
                                  {curators.map((curator) => (
                                    <SelectItem key={curator} value={curator}>
                                      {curator}
                                    </SelectItem>
                                  ))}
                                </SelectContent>
                              </Select>
                            </div>
                            <div>
                              <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                                Дата закінчення
                              </Label>
                              <Input
                                type="date"
                                value={editFormData.expiryDate}
                                onChange={(e) =>
                                  setEditFormData({ ...editFormData, expiryDate: e.target.value })
                                }
                                className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] focus:bg-white focus:border-[#0052CC]"
                              />
                            </div>
                          </div>
                          <div className="flex items-center gap-3 mt-6 pt-6 border-t border-[#DFE1E6]">
                            <Button
                              onClick={handleEditDocument}
                              className="bg-[#0052CC] hover:bg-[#0747A6] text-white text-sm"
                            >
                              <Save className="w-4 h-4 mr-2" />
                              Зберегти
                            </Button>
                            <Button
                              variant="outline"
                              onClick={() => setIsEditingInfo(false)}
                              className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7] text-sm"
                            >
                              <X className="w-4 h-4 mr-2" />
                              Скасувати
                            </Button>
                          </div>
                        </>
                      )}
                    </CardContent>
                  </CollapsibleContent>
                </Card>
              </Collapsible>

              {/* Activity History */}
              <Collapsible open={isHistoryOpen} onOpenChange={setIsHistoryOpen}>
                <Card className="bg-white border border-[#DFE1E6]">
                  <CollapsibleTrigger asChild>
                    <CardHeader className="border-b border-[#DFE1E6] cursor-pointer hover:bg-[#F4F5F7] transition-colors">
                      <div className="flex items-center gap-2">
                        <ChevronRight className={`w-4 h-4 text-[#5E6C84] transition-transform ${isHistoryOpen ? 'rotate-90' : ''}`} />
                        <CardTitle className="text-[#172B4D] text-sm uppercase tracking-wide">
                          Історія активності
                        </CardTitle>
                      </div>
                    </CardHeader>
                  </CollapsibleTrigger>
                  <CollapsibleContent>
                    <CardContent className="pt-6">
                      <div className="space-y-4">
                        {history.map((entry, index) => (
                          <div
                            key={index}
                            className="flex gap-3 pb-4 border-b border-[#DFE1E6] last:border-0 last:pb-0"
                          >
                            <div className="shrink-0">
                              <Clock className="w-4 h-4 text-[#5E6C84] mt-0.5" />
                            </div>
                            <div className="flex-1 text-xs">
                              <p className="text-[#172B4D] mb-1">
                                {entry.action}
                                {entry.oldStatus &&
                                  entry.newStatus && (
                                    <>
                                      {" з "}
                                      <span className="text-[#5E6C84]">
                                        {entry.oldStatus}
                                      </span>
                                      {" на "}
                                      <span className="text-[#0052CC]">
                                        {entry.newStatus}
                                      </span>
                                    </>
                                  )}
                              </p>
                              <p className="text-[#5E6C84]">
                                {entry.date} • {entry.time}
                              </p>
                              <p className="text-[#5E6C84]">
                                {entry.user}
                              </p>
                            </div>
                          </div>
                        ))}
                      </div>
                    </CardContent>
                  </CollapsibleContent>
                </Card>
              </Collapsible>
            </div>

            {/* Right Column - 1/3 width */}
            <div className="space-y-6">
              {/* Files & Attachments */}
              <Collapsible open={isFilesOpen} onOpenChange={setIsFilesOpen}>
                <Card className="bg-white border border-[#DFE1E6]">
                  <CollapsibleTrigger asChild>
                    <CardHeader className="border-b border-[#DFE1E6] cursor-pointer hover:bg-[#F4F5F7] transition-colors">
                      <div className="flex items-center gap-2">
                        <ChevronRight className={`w-4 h-4 text-[#5E6C84] transition-transform ${isFilesOpen ? 'rotate-90' : ''}`} />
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
                          isDragging ? "border-[#0052CC] bg-[#DEEBFF]" : "border-[#DFE1E6] bg-[#FAFBFC]"
                        }`}
                        onDragOver={handleDragOver}
                        onDragLeave={handleDragLeave}
                        onDrop={handleDrop}
                      >
                        <div className="flex items-center gap-3 py-1">
                          <Upload className={`w-8 h-8 shrink-0 ${isDragging ? "text-[#0052CC]" : "text-[#5E6C84]"}`} />
                          <div className="flex-1">
                            <p className={`text-sm ${isDragging ? "text-[#0052CC]" : "text-[#172B4D]"}`}>
                              Перетягніть файли сюди
                            </p>
                            <p className="text-xs text-[#5E6C84]">
                              Підтримуються: PDF, DOC, DOCX, JPG, PNG
                            </p>
                          </div>
                        </div>
                      </div>

                      {/* Files List */}
                      <div className="space-y-2 mb-4">
                        {uploadedFiles.map((file, index) => (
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
                                <FileText className={`w-8 h-8 shrink-0 ${
                                  selectedFileIndex === index ? "text-[#0052CC]" : "text-[#5E6C84]"
                                }`} />
                                <div className="flex-1 min-w-0">
                                  <p className={`text-sm truncate ${
                                    selectedFileIndex === index ? "text-[#0052CC]" : "text-[#172B4D]"
                                  }`}>
                                    {file.name}
                                  </p>
                                  <p className="text-xs text-[#5E6C84]">
                                    {file.size} • {file.type} • {file.uploadDate}
                                  </p>
                                </div>
                              </button>
                              <button
                                onClick={() => {
                                  setToastMessage("Файл завантажено");
                                  setShowSuccessToast(true);
                                  setTimeout(() => setShowSuccessToast(false), 3000);
                                }}
                                className="shrink-0 p-2 rounded-md text-[#5E6C84] hover:bg-[#F4F5F7] transition-colors focus:outline-none focus:ring-0"
                                title="Завантажити файл"
                              >
                                <Download className="w-4 h-4" />
                              </button>
                            </div>
                          </div>
                        ))}
                      </div>

                      {/* Preview */}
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
                            <p className="text-xs text-[#172B4D] mb-1">Клікніть для перегляду</p>
                            <p className="text-xs text-[#5E6C84] px-4 truncate">{uploadedFiles[selectedFileIndex].name}</p>
                          </div>
                        </button>
                      </div>
                    </CardContent>
                  </CollapsibleContent>
                </Card>
              </Collapsible>
            </div>
          </div>
        </div>
      </div>

      {/* Decline Modal */}
      <Dialog
        open={showDeclineModal}
        onOpenChange={setShowDeclineModal}
      >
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
            <p className="text-sm text-[#5E6C84] mb-3">
              Please provide a reason for declining this
              document.
            </p>
            <label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
              Reason for Decline *
            </label>
            <textarea
              value={declineReason}
              onChange={(e) => setDeclineReason(e.target.value)}
              placeholder="Enter reason..."
              rows={4}
              className="w-full px-3 py-2 bg-[#FAFBFC] border border-[#DFE1E6] text-sm text-[#172B4D] placeholder-[#5E6C84] focus:outline-none focus:bg-white focus:border-[#0052CC] resize-none"
            />
          </div>
          <DialogFooter className="border-t border-[#DFE1E6] px-6 py-4 flex gap-3">
            <Button
              variant="outline"
              onClick={() => {
                setShowDeclineModal(false);
                setDeclineReason("");
              }}
              className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7] text-sm"
            >
              Cancel
            </Button>
            <Button
              onClick={handleDecline}
              disabled={!declineReason.trim()}
              className="bg-[#DE350B] hover:bg-[#BF2600] text-white text-sm disabled:opacity-50 disabled:cursor-not-allowed"
            >
              Decline Document
            </Button>
          </DialogFooter>
        </DialogContent>
      </Dialog>

      {/* Success Toast */}
      {showSuccessToast && (
        <div className="fixed bottom-8 right-8 bg-[#36B37E] text-white px-6 py-3 shadow-lg border border-[#00875A] z-50 flex items-center gap-3">
          <CheckCircle className="w-5 h-5" />
          <span className="text-sm">{toastMessage}</span>
        </div>
      )}

      {/* File Preview Modal */}
      <Dialog open={showFilePreview} onOpenChange={setShowFilePreview}>
        <DialogContent className="max-w-6xl bg-white border border-[#DFE1E6] p-0 h-[80vh]">
          <DialogHeader className="border-b border-[#DFE1E6] px-8 py-3">
            <div>
              <DialogTitle className="text-[#172B4D] mb-1">
                {uploadedFiles[selectedFileIndex].name}
              </DialogTitle>
              <DialogDescription className="text-xs text-[#5E6C84]">
                {uploadedFiles[selectedFileIndex].size} • {uploadedFiles[selectedFileIndex].type} • Завантажено: {uploadedFiles[selectedFileIndex].uploadDate}
              </DialogDescription>
            </div>
          </DialogHeader>
          <div className="px-8 py-4 flex-1 overflow-auto">
            <div className="bg-gradient-to-br from-[#F4F5F7] to-[#EBECF0] border-2 border-[#DFE1E6] rounded-lg p-12 flex items-center justify-center min-h-full shadow-inner">
              <div className="text-center">
                <div className="bg-white rounded-full p-8 inline-block mb-6 shadow-lg">
                  <FileText className="w-32 h-32 text-[#0052CC]" />
                </div>
                <p className="text-lg text-[#172B4D] mb-3">Попередній перегляд документа</p>
                <p className="text-[#5E6C84] max-w-md mx-auto">{uploadedFiles[selectedFileIndex].name}</p>
              </div>
            </div>
          </div>
        </DialogContent>
      </Dialog>
    </div>
  );
}