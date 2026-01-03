import { useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import {
  ChevronRight,
  ChevronDown,
  ChevronLeft,
  Calendar,
  Phone,
  Mail,
  MapPin,
  User,
  Clock,
  Plus,
  Edit,
  Save,
  X,
} from "lucide-react";
import { Button } from "../../../shared/button";
import { Card, CardContent, CardHeader, CardTitle } from "../../../shared/card";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "../../../shared/select";
import { StatusBadge } from "../../../shared/status-badge";
import { AssignPhoneModal } from "./assign-phone-modal";
import { AddDocumentModal } from "../document-list/add-document-modal";
import { AddAddressModal } from "./add-address-modal";
import { Input } from "../../../shared/input";
import { Label } from "../../../shared/label";
import {
  Collapsible,
  CollapsibleContent,
  CollapsibleTrigger,
} from "../../../shared/collapsible";
import {
  getStudentById,
  getDocumentsByStudentId,
  getVisitsByStudentId,
  getPhoneByStudentId,
  getAddressesByStudentId,
  getDaysUntil,
  type DocumentStatus,
  type Stage,
} from "../../../shared/api/mockData";

export function StudentDetail() {
  const { studentId } = useParams<{ studentId: string }>();
  const navigate = useNavigate();
  
  const [showPhoneModal, setShowPhoneModal] = useState(false);
  const [showAddDocumentModal, setShowAddDocumentModal] = useState(false);
  const [showAddAddressModal, setShowAddAddressModal] = useState(false);
  const [assignedPhoneId, setAssignedPhoneId] = useState<string | undefined>(undefined);
  const [studentData, setStudentData] = useState(() => getStudentById(studentId || null));
  const [isEditingInfo, setIsEditingInfo] = useState(false);
  const [editFormData, setEditFormData] = useState({
    name: "",
    email: "",
    phone: "",
    city: "",
    university: "",
    parentName: "",
    parentPhone: "",
  });
  
  // Collapsible states
  const [isInfoOpen, setIsInfoOpen] = useState(true);
  const [isDocsOpen, setIsDocsOpen] = useState(true);
  const [isHistoryOpen, setIsHistoryOpen] = useState(true);
  const [isAddressesOpen, setIsAddressesOpen] = useState(true);

  // Pagination for documents
  const [docsCurrentPage, setDocsCurrentPage] = useState(1);
  const docsItemsPerPage = 5;

  const student = studentData;
  const documents = getDocumentsByStudentId(studentId || "");
  const visits = getVisitsByStudentId(studentId || "");
  const addresses = getAddressesByStudentId(studentId || "");

  // Paginated documents
  const totalDocsPages = Math.ceil(documents.length / docsItemsPerPage);
  const currentDocs = documents.slice(
    (docsCurrentPage - 1) * docsItemsPerPage,
    docsCurrentPage * docsItemsPerPage
  );

  // Initialize assigned phone
  useState(() => {
    if (student?.slovakPhoneId) {
      setAssignedPhoneId(student.slovakPhoneId);
    }
  });

  const phone = getPhoneByStudentId(assignedPhoneId || studentId || "");

  if (!student) {
    return (
      <div className="p-8">
        <p className="text-[#5E6C84]">Student not found</p>
      </div>
    );
  }

  const expiringDocs = documents.filter((doc) => {
    const days = getDaysUntil(doc.expiryDate);
    return days >= 0 && days <= 30;
  });

  const upcomingVisits = visits
    .filter((visit) => {
      const visitDate = new Date(visit.dateTime);
      const today = new Date("2024-11-13");
      return visitDate >= today;
    })
    .sort(
      (a, b) =>
        new Date(a.dateTime).getTime() - new Date(b.dateTime).getTime()
    );

  const handleAssignPhone = (phoneId: string) => {
    setAssignedPhoneId(phoneId);
    console.log("Assigned phone:", phoneId, "to student:", studentId);
  };

  const handleSaveStudent = (updatedData: Partial<typeof student>) => {
    setStudentData((prev) => (prev ? { ...prev, ...updatedData } : prev));
    console.log("Student updated:", updatedData);
  };

  const handleAddDocument = (documentData: any) => {
    console.log("Document added:", documentData, "for student:", studentId);
  };

  const handleAddAddress = (addressData: any) => {
    console.log("Address added:", addressData, "for student:", studentId);
  };

  const handleStartEditInfo = () => {
    setEditFormData({
      name: student.name,
      email: student.email,
      phone: student.phone,
      city: student.city,
      university: student.university,
      parentName: student.parentName,
      parentPhone: student.parentPhone,
    });
    setIsEditingInfo(true);
  };

  const handleCancelEditInfo = () => {
    setIsEditingInfo(false);
  };

  const handleSaveEditInfo = () => {
    handleSaveStudent(editFormData);
    setIsEditingInfo(false);
  };

  const handleStageChange = (newStage: Stage) => {
    handleSaveStudent({ stage: newStage });
  };

  const stages: Stage[] = [
    'ЗАЯВА',
    'ЗАРАХУВАННЯ',
    'ПЕРЕЇЗД',
    'ЛЕГАЛІЗАЦІЯ',
    'АРХІВ',
  ];

  const [history] = useState([
    {
      date: "2024-09-15",
      time: "10:30",
      action: "Профіль студента створено",
      user: "Anna Petrenko",
      oldStatus: null,
      newStatus: "Application" as const,
    },
    {
      date: "2024-10-01",
      time: "14:20",
      action: "Етап змінено",
      user: "Viktor Kovalchuk",
      oldStatus: "Application" as const,
      newStatus: "Contract & Payment" as const,
    },
    {
      date: "2024-10-15",
      time: "09:15",
      action: "Документ завантажено",
      user: "Система",
      oldStatus: null,
      newStatus: null,
    },
  ]);

  return (
    <div className="flex-1 bg-[#F4F5F7]">
      {/* Breadcrumbs */}
      <div className="bg-white border-b border-[#DFE1E6] px-8 py-4">
        <div className="flex items-center justify-between">
          <div className="flex items-center gap-2 text-sm">
            <button
              onClick={() => navigate('/')}
              className="text-[#5E6C84] hover:text-[#0052CC] hover:underline"
            >
              Студенти
            </button>
            <ChevronRight className="w-4 h-4 text-[#5E6C84]" />
            <span className="text-[#172B4D]">{student.name}</span>
          </div>
          <Select value={student.stage} onValueChange={handleStageChange}>
            <SelectTrigger className="w-auto border-none bg-transparent p-0 h-auto hover:bg-transparent focus:ring-0">
              <StatusBadge status={student.stage} size="sm" />
            </SelectTrigger>
            <SelectContent>
              {stages.map((stage) => (
                <SelectItem key={stage} value={stage}>
                  {stage}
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
              {/* Student Information */}
              <Collapsible open={isInfoOpen} onOpenChange={setIsInfoOpen}>
                <Card className="bg-white border border-[#DFE1E6]">
                  <CollapsibleTrigger asChild>
                    <CardHeader className="border-b border-[#DFE1E6] cursor-pointer hover:bg-[#F4F5F7] transition-colors">
                      <div className="flex items-center justify-between">
                        <div className="flex items-center gap-2">
                          <ChevronRight className={`w-4 h-4 text-[#5E6C84] transition-transform ${isInfoOpen ? 'rotate-90' : ''}`} />
                          <CardTitle className="text-[#172B4D] text-sm uppercase tracking-wide">
                            Інформація про студента
                          </CardTitle>
                        </div>
                        {!isEditingInfo && (
                          <Button
                            variant="outline"
                            size="sm"
                            onClick={(e) => {
                              e.stopPropagation();
                              handleStartEditInfo();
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
                                Повне ім'я
                              </p>
                              <p className="text-sm text-[#172B4D]">{student.name}</p>
                            </div>
                            <div>
                              <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                                Електронна пошта
                              </p>
                              <p className="text-sm text-[#172B4D]">{student.email}</p>
                            </div>
                            <div>
                              <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                                Телефон
                              </p>
                              <p className="text-sm text-[#172B4D]">{student.phone}</p>
                            </div>
                            <div>
                              <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                                Місто
                              </p>
                              <p className="text-sm text-[#172B4D]">{student.city}</p>
                            </div>
                            <div>
                              <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                                Університет
                              </p>
                              <p className="text-sm text-[#172B4D]">{student.university}</p>
                            </div>
                            <div>
                              <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                                Куратор
                              </p>
                              <div className="flex items-center gap-2">
                                <div className="w-6 h-6 bg-[#0052CC] rounded-full flex items-center justify-center text-xs text-white">
                                  {student.curatorAvatar}
                                </div>
                                <span className="text-sm text-[#172B4D]">{student.curator}</span>
                              </div>
                            </div>
                          </div>
                          <div className="pt-6 border-t border-[#DFE1E6] mt-6">
                            <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                              Контакт батьків
                            </p>
                            <p className="text-sm text-[#172B4D]">
                              {student.parentName} • {student.parentPhone}
                            </p>
                          </div>
                        </>
                      ) : (
                        <>
                          <div className="grid grid-cols-2 gap-6">
                            <div>
                              <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                                Повне ім'я
                              </Label>
                              <Input
                                value={editFormData.name}
                                onChange={(e) => setEditFormData({ ...editFormData, name: e.target.value })}
                                className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] focus:bg-white focus:border-[#0052CC]"
                              />
                            </div>
                            <div>
                              <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                                Електронна пошта
                              </Label>
                              <Input
                                type="email"
                                value={editFormData.email}
                                onChange={(e) => setEditFormData({ ...editFormData, email: e.target.value })}
                                className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] focus:bg-white focus:border-[#0052CC]"
                              />
                            </div>
                            <div>
                              <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                                Телефон
                              </Label>
                              <Input
                                value={editFormData.phone}
                                onChange={(e) => setEditFormData({ ...editFormData, phone: e.target.value })}
                                className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] focus:bg-white focus:border-[#0052CC]"
                              />
                            </div>
                            <div>
                              <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                                Місто
                              </Label>
                              <Input
                                value={editFormData.city}
                                onChange={(e) => setEditFormData({ ...editFormData, city: e.target.value })}
                                className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] focus:bg-white focus:border-[#0052CC]"
                              />
                            </div>
                            <div>
                              <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                                Університет
                              </Label>
                              <Input
                                value={editFormData.university}
                                onChange={(e) => setEditFormData({ ...editFormData, university: e.target.value })}
                                className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] focus:bg-white focus:border-[#0052CC]"
                              />
                            </div>
                          </div>
                          <div className="pt-6 border-t border-[#DFE1E6] mt-6 grid grid-cols-2 gap-6">
                            <div>
                              <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                                Ім'я батька/матері
                              </Label>
                              <Input
                                value={editFormData.parentName}
                                onChange={(e) => setEditFormData({ ...editFormData, parentName: e.target.value })}
                                className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] focus:bg-white focus:border-[#0052CC]"
                              />
                            </div>
                            <div>
                              <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                                Телефон батька/матері
                              </Label>
                              <Input
                                value={editFormData.parentPhone}
                                onChange={(e) => setEditFormData({ ...editFormData, parentPhone: e.target.value })}
                                className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] focus:bg-white focus:border-[#0052CC]"
                              />
                            </div>
                          </div>
                          <div className="flex gap-3 mt-6 pt-6 border-t border-[#DFE1E6]">
                            <Button
                              onClick={handleSaveEditInfo}
                              className="bg-[#0052CC] hover:bg-[#0747A6] text-white text-sm"
                            >
                              <Save className="w-4 h-4 mr-2" />
                              Зберегти зміни
                            </Button>
                            <Button
                              variant="outline"
                              onClick={handleCancelEditInfo}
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

              {/* Documents */}
              <Collapsible open={isDocsOpen} onOpenChange={setIsDocsOpen}>
                <Card className="bg-white border border-[#DFE1E6]">
                  <CollapsibleTrigger asChild>
                    <CardHeader className="border-b border-[#DFE1E6] cursor-pointer hover:bg-[#F4F5F7] transition-colors">
                      <div className="flex items-center justify-between">
                        <div className="flex items-center gap-2">
                          <ChevronRight className={`w-4 h-4 text-[#5E6C84] transition-transform ${isDocsOpen ? 'rotate-90' : ''}`} />
                          <CardTitle className="text-[#172B4D] text-sm uppercase tracking-wide">
                            Документи
                          </CardTitle>
                        </div>
                        <Button
                          variant="outline"
                          size="sm"
                          onClick={() => setShowAddDocumentModal(true)}
                          className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7] text-xs"
                        >
                          <Plus className="w-4 h-4 mr-2" />
                          Додати документ
                        </Button>
                      </div>
                    </CardHeader>
                  </CollapsibleTrigger>
                  <CollapsibleContent>
                    <CardContent className="p-0">
                      <div className="overflow-x-auto">
                        <table className="w-full">
                          <thead>
                            <tr className="border-b border-[#DFE1E6] bg-[#F4F5F7]">
                              <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">
                                Тип документа
                              </th>
                              <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">
                                Статус
                              </th>
                              <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">
                                Дата закінчення
                              </th>
                              <th className="text-center py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">
                                Залишилось нів
                              </th>
                            </tr>
                          </thead>
                          <tbody>
                            {currentDocs.map((doc) => {
                                const daysLeft = getDaysUntil(doc.expiryDate);
                                return (
                                  <tr
                                    key={doc.id}
                                    className="border-b border-[#DFE1E6] hover:bg-[#F4F5F7] cursor-pointer transition-colors"
                                    onClick={() => navigate(`/documents/${doc.id}`)}
                                  >
                                    <td className="py-3 px-4 text-sm text-[#0052CC] hover:underline">
                                      {doc.type}
                                    </td>
                                    <td className="py-3 px-4">
                                      <StatusBadge status={doc.status} size="sm" />
                                    </td>
                                    <td className="py-3 px-4 text-sm text-[#5E6C84]">
                                      {doc.expiryDate}
                                    </td>
                                    <td className="py-3 px-4 text-center">
                                      <span
                                        className={`inline-flex items-center px-2 py-1 text-xs uppercase tracking-wide border rounded-md ${
                                          daysLeft < 0
                                            ? "bg-[#FFEBE6] text-[#DE350B] border-[#FF8F73]"
                                            : daysLeft <= 3
                                            ? "bg-[#FFF7D6] text-[#FF991F] border-[#FFAB00]"
                                            : "bg-[#E3FCEF] text-[#006644] border-[#57D9A3]"
                                        }`}
                                      >
                                        {daysLeft < 0 ? "Прострочено" : `${daysLeft} днів`}
                                      </span>
                                    </td>
                                  </tr>
                                );
                              })}
                          </tbody>
                        </table>
                      </div>
                      {totalDocsPages > 1 && (
                        <div className="flex justify-center mt-4">
                          <Button
                            variant="outline"
                            size="sm"
                            onClick={() => setDocsCurrentPage(docsCurrentPage - 1)}
                            disabled={docsCurrentPage === 1}
                            className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7] text-xs"
                          >
                            <ChevronLeft className="w-4 h-4 mr-2" />
                            Попередня
                          </Button>
                          <Button
                            variant="outline"
                            size="sm"
                            onClick={() => setDocsCurrentPage(docsCurrentPage + 1)}
                            disabled={docsCurrentPage * docsItemsPerPage >= documents.length}
                            className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7] text-xs"
                          >
                            Наступна
                            <ChevronRight className="w-4 h-4 ml-2" />
                          </Button>
                        </div>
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
                      <div className="flex items-center justify-between">
                        <div className="flex items-center gap-2">
                          <ChevronRight className={`w-4 h-4 text-[#5E6C84] transition-transform ${isHistoryOpen ? 'rotate-90' : ''}`} />
                          <CardTitle className="text-[#172B4D] text-sm uppercase tracking-wide">
                            Історія активності
                          </CardTitle>
                        </div>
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
                                {entry.oldStatus && entry.newStatus && (
                                  <>
                                    {" from "}
                                    <span className="text-[#5E6C84]">
                                      {entry.oldStatus}
                                    </span>
                                    {" to "}
                                    <span className="text-[#0052CC]">
                                      {entry.newStatus}
                                    </span>
                                  </>
                                )}
                              </p>
                              <p className="text-[#5E6C84]">
                                {entry.date} • {entry.time}
                              </p>
                              <p className="text-[#5E6C84]">{entry.user}</p>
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
              {/* Addresses */}
              <Collapsible open={isAddressesOpen} onOpenChange={setIsAddressesOpen}>
                <Card className="bg-white border border-[#DFE1E6]">
                  <CollapsibleTrigger asChild>
                    <CardHeader className="border-b border-[#DFE1E6] cursor-pointer hover:bg-[#F4F5F7] transition-colors">
                      <div className="flex items-center justify-between">
                        <div className="flex items-center gap-2">
                          <ChevronRight className={`w-4 h-4 text-[#5E6C84] transition-transform ${isAddressesOpen ? 'rotate-90' : ''}`} />
                          <CardTitle className="text-[#172B4D] text-sm uppercase tracking-wide">
                            Адреси
                          </CardTitle>
                        </div>
                        <Button
                          variant="outline"
                          size="sm"
                          onClick={() => setShowAddAddressModal(true)}
                          className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7] text-xs"
                        >
                          <Plus className="w-4 h-4 mr-2" />
                          Додати
                        </Button>
                      </div>
                    </CardHeader>
                  </CollapsibleTrigger>
                  <CollapsibleContent>
                    <CardContent className="pt-6">
                      {addresses.length > 0 ? (
                        <div className="space-y-4">
                          {addresses.map((addr) => (
                            <div
                              key={addr.id}
                              className="p-3 border border-[#DFE1E6] bg-[#F4F5F7]"
                            >
                              <div className="flex items-center justify-between mb-2">
                                <span className="inline-flex items-center px-2 py-1 text-xs uppercase tracking-wide border bg-white text-[#0052CC] border-[#0052CC]">
                                  {addr.type}
                                </span>
                                {addr.dormName && (
                                  <span className="text-xs text-[#5E6C84]">
                                    {addr.dormName}
                                  </span>
                                )}
                              </div>
                              <div className="space-y-2">
                                <div>
                                  <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1">
                                    Адреса
                                  </p>
                                  <p className="text-sm text-[#172B4D]">{addr.street}</p>
                                </div>
                                <div className="grid grid-cols-2 gap-2">
                                  <div>
                                    <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1">
                                      Місто
                                    </p>
                                    <p className="text-sm text-[#172B4D]">{addr.city}</p>
                                  </div>
                                  <div>
                                    <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1">
                                      Поштовий індекс
                                    </p>
                                    <p className="text-sm text-[#172B4D]">{addr.postalCode}</p>
                                  </div>
                                </div>
                                <div>
                                  <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1">
                                    Країна
                                  </p>
                                  <p className="text-sm text-[#172B4D]">{addr.country}</p>
                                </div>
                                {addr.validFrom && (
                                  <div className="text-xs text-[#5E6C84] pt-2 border-t border-[#DFE1E6]">
                                    Дійсно: {addr.validFrom}
                                    {addr.validTo && ` - ${addr.validTo}`}
                                  </div>
                                )}
                              </div>
                            </div>
                          ))}
                        </div>
                      ) : (
                        <p className="text-sm text-[#5E6C84] text-center py-4">
                          Адреси не додано
                        </p>
                      )}
                    </CardContent>
                  </CollapsibleContent>
                </Card>
              </Collapsible>

              {/* Expiring Documents Alert */}
              {expiringDocs.length > 0 && (
                <Card className="bg-[#FFF7D6] border border-[#FFAB00]">
                  <CardContent className="pt-6">
                    <div className="flex gap-3">
                      <Calendar className="w-5 h-5 text-[#FF991F] shrink-0" />
                      <div>
                        <p className="text-sm text-[#172B4D] mb-1">
                          {expiringDocs.length} {expiringDocs.length === 1 ? "документ" : expiringDocs.length < 5 ? "документи" : "документів"} закінчується незабаром
                        </p>
                        <p className="text-xs text-[#5E6C84]">
                          Перевірте розділ документів нижче
                        </p>
                      </div>
                    </div>
                  </CardContent>
                </Card>
              )}
            </div>
          </div>
        </div>
      </div>

      {/* Assign Phone Modal */}
      <AssignPhoneModal
        open={showPhoneModal}
        onClose={() => setShowPhoneModal(false)}
        onAssign={handleAssignPhone}
        currentPhoneId={assignedPhoneId}
        studentName={student.name}
      />

      {/* Add Document Modal */}
      {student && (
        <AddDocumentModal
          open={showAddDocumentModal}
          onClose={() => setShowAddDocumentModal(false)}
          onAdd={handleAddDocument}
          studentName={student.name}
          studentId={student.id}
        />
      )}

      {/* Add Address Modal */}
      {student && (
        <AddAddressModal
          open={showAddAddressModal}
          onClose={() => setShowAddAddressModal(false)}
          onAdd={handleAddAddress}
          studentName={student.name}
          studentId={student.id}
        />
      )}
    </div>
  );
}