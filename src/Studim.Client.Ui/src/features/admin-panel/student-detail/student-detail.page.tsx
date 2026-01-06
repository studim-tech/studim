import { useState } from "react";
import { useParams, useNavigate } from "react-router-dom";
import {
  ChevronRight,
  Calendar,
  Loader2,
} from "lucide-react";
import { Card, CardContent} from "../../../shared/card";
import { AssignPhoneModal } from "./assign-phone-modal";
import { AddDocumentModal } from "./add-document-modal";
import { AddAddressModal } from "./add-address-modal";
import {
  getDocumentsByStudentId,
  getPhoneByStudentId,
  getDaysUntil,
} from "../../../shared/api/mockData";
import { useStudent, getStudentFullName } from "../../../shared/api/students";
import { StudentInfoCard } from "./student-info-card";
import { DocumentsCard } from "./documents-card";
import { ActivityHistoryCard } from "./activity-history-card";
import { AddressCard } from "./address-card";
import { ErrorCard } from "../../../shared/error-card";
import { StatusDropdown } from "./status-dropdown";

type ModalState =
  | { type: "none" }
  | { type: "assignPhone" }
  | { type: "addDocument" }
  | { type: "addAddress" };

export function StudentDetail() {
  const { studentId } = useParams<{ studentId: string }>();
  const navigate = useNavigate();

  const [assignedPhoneId, setAssignedPhoneId] = useState<string | undefined>(undefined);


  const [modal, setModal] = useState<ModalState>({ type: "none" });

  const openAddAddress = () => setModal({ type: "addAddress" });
  const openAddDocument = () => setModal({ type: "addDocument" });
  const openAssignPhone = () => setModal({ type: "assignPhone" });

  const closeModal = () => setModal({ type: "none" });

  // Fetch student from API - after all useState hooks
  const {
    data: student,
    isLoading,
    isError,
    error,
    refetch
  } = useStudent(Number(studentId) || 0);

  // Mock data for documents, visits, addresses (until backend is ready)
  const documents = getDocumentsByStudentId(studentId || "");

  const phone = getPhoneByStudentId(assignedPhoneId || studentId || "");

  // Loading state
  if (isLoading) {
    return (
      <div className="flex-1 bg-[#F4F5F7] flex items-center justify-center min-h-[400px]">
        <div className="flex flex-col items-center gap-3">
          <Loader2 className="w-8 h-8 animate-spin text-[#0052CC]" />
          <p className="text-[#5E6C84] text-sm">Завантаження студента...</p>
        </div>
      </div>
    );
  }

  // Error state
  if (isError) {
   return <ErrorCard error={error instanceof Error ? error : null} refetch={refetch} />
  }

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

  const handleAssignPhone = (phoneId: string) => {
    setAssignedPhoneId(phoneId);
    console.log("Assigned phone:", phoneId, "to student:", studentId);
  };

  const handleAddDocument = (documentData: unknown) => {
    console.log("Document added:", documentData, "for student:", studentId);
  };

  const handleAddAddress = (addressData: unknown) => {
    console.log("Address added:", addressData, "for student:", studentId);
  };

  // Get full student name
  const studentFullName = getStudentFullName(student);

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
            <span className="text-[#172B4D]">{studentFullName}</span>
          </div>
          <div className="flex items-center gap-4">
            <StatusDropdown studentId={student.id} />
            <span className="text-sm text-[#5E6C84]">
              ID: #{student.id}
            </span>
          </div>
        </div>
      </div>

      {/* Main Content */}
      <div className="px-8 py-6">
        <div className="max-w-7xl mx-auto">
          <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
            {/* Left Column - 2/3 width */}
            <div className="lg:col-span-2 space-y-6">
              <StudentInfoCard
                studentId={student.id}
                firstName={student.firstName}
                lastName={student.lastName}
                email={student.email}
              />
              <DocumentsCard studentId={student.id} onAddClick={openAddDocument} />
              <ActivityHistoryCard />
            </div>

            {/* Right Column - 1/3 width */}
            <div className="space-y-6">
              <AddressCard onAddClick={openAddAddress} />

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
        isOpen={modal.type === "assignPhone"}
        onClose={closeModal}
        onAssign={handleAssignPhone}
        currentPhoneId={assignedPhoneId}
        studentName={studentFullName}
      />

      {/* Add Document Modal */}
      {student && (
        <AddDocumentModal
          isOpen={modal.type === "addDocument"}
          onClose={closeModal}
          onAdd={handleAddDocument}
          studentName={studentFullName}
          studentId={String(student.id)}
        />
      )}

      {/* Add Address Modal */}
      {student && (
        <AddAddressModal
          isOpen={modal.type === "addAddress"}
          onClose={closeModal}
          onAdd={handleAddAddress}
          studentName={studentFullName}
          studentId={String(student.id)}
        />
      )}
    </div>
  );
}