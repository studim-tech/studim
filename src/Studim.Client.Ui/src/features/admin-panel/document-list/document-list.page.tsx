import { useState, useEffect, useRef } from "react";
import { useNavigate } from "react-router-dom";
import { Plus, Loader2, AlertCircle } from "lucide-react";
import { Button } from "../../../shared/button";
import { Card, CardContent } from "../../../shared/card";
import { StatusBadge } from "../../../shared/status-badge";
import { useDocuments, DocumentState } from "../../../shared/api/documents";
import { AddDocumentModal } from "../student-detail/add-document-modal";
import { ColumnFilterDropdown } from "../../../shared/column-filter-dropdown";
import { Pagination } from "../../../shared/pagination";
import type { DocumentStatus, DocumentType } from "../../../shared/api/mockData";
import { students } from "../../../shared/api/mockData";

// Helper to convert DocumentState enum to display label
function getStatusLabel(state: DocumentState): DocumentStatus {
  const mapping: Record<DocumentState, DocumentStatus> = {
    [DocumentState.Pending]: 'Завантажено',
    [DocumentState.Uploaded]: 'Завантажено',
    [DocumentState.Sent]: 'Надіслано',
    [DocumentState.Received]: 'Отримано',
    [DocumentState.Approved]: 'Прийнято',
    [DocumentState.Rejected]: 'Відхилено',
  };
  return mapping[state];
}

// Helper to get full student name
function getStudentFullName(firstName: string | null, lastName: string | null): string {
  const parts = [firstName, lastName].filter(Boolean);
  return parts.length > 0 ? parts.join(' ') : 'Невідомий студент';
}

export function ExpiringDocuments() {
  const navigate = useNavigate();
  const [searchQuery, setSearchQuery] = useState("");
  const [isAddDocumentModalOpen, setIsAddDocumentModalOpen] = useState(false);
  const [currentPage, setCurrentPage] = useState(1);
  const [itemsPerPage, setItemsPerPage] = useState(10);
  const containerRef = useRef<HTMLDivElement>(null);
  const tableRef = useRef<HTMLTableElement>(null);

  // Fetch documents from API
  const { 
    data: documentsResponse, 
    isLoading, 
    isError, 
    error,
    refetch 
  } = useDocuments({
    page: currentPage,
    limit: itemsPerPage,
    filter: searchQuery || undefined,
  });

  // Dynamic items per page calculation
  useEffect(() => {
    const calculateItemsPerPage = () => {
      const windowHeight = window.innerHeight;
      const headerHeight = 64; // Top header
      const pageHeaderHeight = 88; // Page title + button section
      const searchBarHeight = 60; // Search bar area
      const tableHeaderHeight = 45; // Table header
      const paginationHeight = 70; // Pagination component
      const padding = 48; // Top and bottom padding (p-6 = 24px each)
      
      const rowHeight = 57; // Height of one table row
      
      const usedSpace = headerHeight + pageHeaderHeight + searchBarHeight + tableHeaderHeight + paginationHeight + padding;
      const availableHeight = windowHeight - usedSpace;
      const calculatedItems = Math.floor(availableHeight / rowHeight);
      
      // Minimum 3 items, maximum 25 items
      const newItemsPerPage = Math.max(3, Math.min(25, calculatedItems));
      setItemsPerPage(newItemsPerPage);
    };

    // Add a small delay to ensure DOM is fully rendered
    const timer = setTimeout(calculateItemsPerPage, 100);
    window.addEventListener('resize', calculateItemsPerPage);

    return () => {
      clearTimeout(timer);
      window.removeEventListener('resize', calculateItemsPerPage);
    };
  }, []);

  // Reset to first page when search changes
  useEffect(() => {
    setCurrentPage(1);
  }, [searchQuery]);

  // Multi-select filters (client-side for now)
  const [selectedStatuses, setSelectedStatuses] = useState<string[]>([]);

  const documents = documentsResponse?.items ?? [];
  const pagination = documentsResponse?.pagination;

  // Client-side filtering for status (backend supports filter param for search)
  const filteredDocs = documents.filter((doc) => {
    if (selectedStatuses.length > 0) {
      const statusLabel = getStatusLabel(doc.state);
      if (!selectedStatuses.includes(statusLabel)) return false;
    }
    return true;
  });

  const statuses: DocumentStatus[] = ['Завантажено', 'Надіслано', 'Отримано', 'Прийнято', 'Відхилено'];

  const handleAddDocument = (documentData: {
    type: DocumentType;
    status: DocumentStatus;
    expiryDate: string;
    notes?: string;
    file?: File;
    studentId?: string;
  }) => {
    console.log("New document added:", documentData);
    // TODO: Implement actual document creation via API
    refetch();
  };

  const totalItems = pagination?.total ?? filteredDocs.length;
  const totalPages = pagination?.totalPages ?? Math.ceil(filteredDocs.length / itemsPerPage);

  // Loading state
  if (isLoading) {
    return (
      <div className="p-6 flex items-center justify-center min-h-[400px]">
        <div className="flex flex-col items-center gap-3">
          <Loader2 className="w-8 h-8 animate-spin text-[#0052CC]" />
          <p className="text-[#5E6C84] text-sm">Завантаження документів...</p>
        </div>
      </div>
    );
  }

  // Error state
  if (isError) {
    return (
      <div className="p-6">
        <Card className="bg-white border border-red-200">
          <CardContent className="pt-6">
            <div className="flex flex-col items-center gap-3 text-center">
              <AlertCircle className="w-12 h-12 text-red-500" />
              <h2 className="text-lg font-medium text-[#172B4D]">Помилка завантаження</h2>
              <p className="text-[#5E6C84] text-sm max-w-md">
                {error instanceof Error ? error.message : 'Не вдалося завантажити документи. Спробуйте пізніше.'}
              </p>
              <Button
                onClick={() => refetch()}
                className="mt-2 bg-[#0052CC] hover:bg-[#0747A6] text-white"
              >
                Спробувати знову
              </Button>
            </div>
          </CardContent>
        </Card>
      </div>
    );
  }

  return (
    <div className="p-6" ref={containerRef}>
      <div className="mb-6 flex items-center justify-between">
        <div>
          <h1 className="text-[#172B4D] text-xl">Документи</h1>
          <p className="text-[#5E6C84] mt-1 text-sm">
            Знайдено документів: {totalItems}
          </p>
        </div>
        <Button
          onClick={() => setIsAddDocumentModalOpen(true)}
          className="bg-[#0052CC] hover:bg-[#0747A6] text-white"
        >
          <Plus className="w-4 h-4 mr-2" />
          Додати документ
        </Button>
      </div>

      {/* Search Bar */}
      <Card className="mb-4 bg-white border border-[#DFE1E6]">
        <CardContent className="pt-5 pb-5">
          <div>
            <label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">Пошук</label>
            <input
              type="text"
              placeholder="Пошук за студентом..."
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              className="w-full px-3 py-1.5 bg-[#FAFBFC] border border-[#DFE1E6] rounded-md text-sm text-[#172B4D] placeholder-[#5E6C84] focus:outline-none focus:bg-white focus:border-[#0052CC] transition-colors"
            />
          </div>
        </CardContent>
      </Card>

      {/* Table */}
      <Card className="bg-white border border-[#DFE1E6]">
        <CardContent className="p-0">
          <div className="overflow-x-auto">
            <table className="w-full" ref={tableRef}>
              <thead>
                <tr className="border-b border-[#DFE1E6] bg-[#F4F5F7]">
                  <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">
                    Ім'я студента
                  </th>
                  <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">
                    ID Вимоги
                  </th>
                  <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">
                    Файли
                  </th>
                  <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">
                    <div className="flex items-center">
                      Статус
                      <ColumnFilterDropdown
                        title="Статус"
                        options={statuses}
                        selected={selectedStatuses}
                        onChange={setSelectedStatuses}
                      />
                    </div>
                  </th>
                  <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">
                    Дата створення
                  </th>
                </tr>
              </thead>
              <tbody>
                {filteredDocs.length === 0 ? (
                  <tr>
                    <td colSpan={5} className="py-8 text-center text-[#5E6C84] text-sm">
                      Документів не знайдено
                    </td>
                  </tr>
                ) : (
                  filteredDocs.map((doc) => {
                    const studentName = getStudentFullName(doc.studentFirstName, doc.studentLastName);
                    const statusLabel = getStatusLabel(doc.state);
                    const createdDate = new Date(doc.createdAt).toLocaleDateString('uk-UA');

                    return (
                      <tr
                        key={doc.id}
                        className="border-b border-[#DFE1E6] hover:bg-[#F4F5F7] cursor-pointer transition-colors"
                        onClick={() => navigate(`/documents/${doc.id}`)}
                      >
                        <td className="py-3 px-4">
                          <button
                            className="text-left"
                            onClick={(e) => {
                              e.stopPropagation();
                              navigate(`/students/${doc.studentId}`);
                            }}
                          >
                            <div className="text-sm text-[#0052CC] hover:underline">
                              {studentName}
                            </div>
                            <div className="text-xs text-[#5E6C84]">
                              ID: {doc.studentId}
                            </div>
                          </button>
                        </td>
                        <td className="py-3 px-4 text-sm text-[#172B4D]">
                          #{doc.requirementId}
                          {doc.isMandatory && (
                            <span className="ml-2 text-xs text-red-500">(Обов'язковий)</span>
                          )}
                        </td>
                        <td className="py-3 px-4 text-sm text-[#5E6C84]">
                          {doc.blobCount} файл(ів)
                        </td>
                        <td className="py-3 px-4">
                          <StatusBadge
                            status={statusLabel}
                            size="sm"
                          />
                        </td>
                        <td className="py-3 px-4 text-sm text-[#5E6C84]">
                          {createdDate}
                        </td>
                      </tr>
                    );
                  })
                )}
              </tbody>
            </table>
          </div>
        </CardContent>
      </Card>

      <Pagination
        currentPage={currentPage}
        totalPages={totalPages}
        onPageChange={setCurrentPage}
        itemsPerPage={itemsPerPage}
        totalItems={totalItems}
      />

      <AddDocumentModal
        open={isAddDocumentModalOpen}
        onClose={() => setIsAddDocumentModalOpen(false)}
        onAdd={handleAddDocument}
        showStudentSelector={true}
        students={students.map((s) => ({
          id: s.id,
          name: s.name,
          city: s.city,
        }))}
      />
    </div>
  );
}