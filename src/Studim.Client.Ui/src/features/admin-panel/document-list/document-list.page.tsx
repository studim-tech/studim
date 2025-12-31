import { useState, useEffect, useRef } from "react";
import { useNavigate } from "react-router-dom";
import { Eye, Plus } from "lucide-react";
import { Button } from "../../../shared/button";
import { Card, CardContent } from "../../../shared/card";
import { StatusBadge } from "../../../shared/status-badge";
import {
  students,
  documents,
  getDaysUntil,
  type DocumentType,
  type DocumentStatus,
} from "../../../shared/api/mockData";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "../../../shared/select";
import { AddDocumentModal } from "../student-detail/add-document-modal";
import { ColumnFilterDropdown } from "../../../shared/column-filter-dropdown";
import { Pagination } from "../../../shared/pagination";

export function ExpiringDocuments() {
  const navigate = useNavigate();
  const [searchQuery, setSearchQuery] = useState("");
  const [isAddDocumentModalOpen, setIsAddDocumentModalOpen] =
    useState(false);
  const [currentPage, setCurrentPage] = useState(1);
  const [itemsPerPage, setItemsPerPage] = useState(10);
  const containerRef = useRef<HTMLDivElement>(null);
  const tableRef = useRef<HTMLTableElement>(null);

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

  // Multi-select filters
  const [selectedCurators, setSelectedCurators] = useState<string[]>([]);
  const [selectedDocTypes, setSelectedDocTypes] = useState<string[]>([]);
  const [selectedExpiryDates, setSelectedExpiryDates] = useState<string[]>([]);
  const [selectedDaysLeft, setSelectedDaysLeft] = useState<string[]>([]);
  const [selectedStatuses, setSelectedStatuses] = useState<string[]>([]);

  const filteredDocs = documents
    .filter((doc) => {
      const daysLeft = getDaysUntil(doc.expiryDate);
      const student = students.find(
        (s) => s.id === doc.studentId,
      );

      if (!student) return false;

      // Days left filter
      if (selectedDaysLeft.length > 0) {
        const matchesDaysFilter = selectedDaysLeft.some(filter => {
          const days = parseInt(filter.replace(' днів', ''));
          return daysLeft >= 0 && daysLeft <= days;
        });
        if (!matchesDaysFilter) return false;
      }

      // Curator filter
      if (selectedCurators.length > 0 && !selectedCurators.includes(student.curator)) return false;

      // Document type filter
      if (selectedDocTypes.length > 0 && !selectedDocTypes.includes(doc.type)) return false;

      // Expiry date filter
      if (selectedExpiryDates.length > 0 && !selectedExpiryDates.includes(doc.expiryDate)) return false;

      // Status filter
      if (selectedStatuses.length > 0 && !selectedStatuses.includes(doc.status)) return false;

      // Search query
      if (searchQuery) {
        const searchLower = searchQuery.toLowerCase();
        const matchesStudent = student.name.toLowerCase().includes(searchLower);
        const matchesCurator = student.curator.toLowerCase().includes(searchLower);
        const matchesDocType = doc.type.toLowerCase().includes(searchLower);
        const matchesNotes = doc.notes?.toLowerCase().includes(searchLower);
        
        if (!matchesStudent && !matchesCurator && !matchesDocType && !matchesNotes) return false;
      }

      return true;
    })
    .sort(
      (a, b) =>
        getDaysUntil(a.expiryDate) - getDaysUntil(b.expiryDate),
    );

  const curators = Array.from(
    new Set(students.map((s) => s.curator)),
  ).sort();
  
  const docTypes: DocumentType[] = [
    "Підтвердження навчання",
    "Довідка про несудимість",
    "Страхування",
    "Картка проживання",
    "Паспорт",
    "Навчальна віза",
    "Медичний сертифікат",
  ];
  
  // Get unique values for new filters
  const expiryDates = Array.from(new Set(documents.map(d => d.expiryDate))).sort();
  const statuses: DocumentStatus[] = ['Завантажено', 'Надіслано', 'Отримано', 'Прийнято', 'Відхилено'];
  const daysLeftOptions = ['7', '14', '30', '60', '90'];

  const handleAddDocument = (documentData: {
    type: DocumentType;
    status: DocumentStatus;
    issueDate: string;
    expiryDate: string;
    notes?: string;
    file?: File;
    studentId?: string;
  }) => {
    console.log("New document added:", documentData);
    // Here you would typically add the document to your backend/state
  };

  const totalPages = Math.ceil(filteredDocs.length / itemsPerPage);
  const currentDocs = filteredDocs.slice(
    (currentPage - 1) * itemsPerPage,
    currentPage * itemsPerPage,
  );

  return (
    <div className="p-6" ref={containerRef}>
      <div className="mb-6 flex items-center justify-between">
        <div>
          <h1 className="text-[#172B4D] text-xl">Документи</h1>
          <p className="text-[#5E6C84] mt-1 text-sm">
            Знайдено документів: {filteredDocs.length}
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
              placeholder="Пошук за студентом, куратором, типом документа..."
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
                    <div className="flex items-center">
                      Ім'я студента / Куратор
                      <ColumnFilterDropdown
                        title="Куратор"
                        options={curators}
                        selected={selectedCurators}
                        onChange={setSelectedCurators}
                      />
                    </div>
                  </th>
                  <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">
                    <div className="flex items-center">
                      Тип документа
                      <ColumnFilterDropdown
                        title="Тип документа"
                        options={docTypes}
                        selected={selectedDocTypes}
                        onChange={setSelectedDocTypes}
                      />
                    </div>
                  </th>
                  <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">
                    <div className="flex items-center">
                      Дата закінчення
                      <ColumnFilterDropdown
                        title="Дата закінчення"
                        options={expiryDates}
                        selected={selectedExpiryDates}
                        onChange={setSelectedExpiryDates}
                      />
                    </div>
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
                </tr>
              </thead>
              <tbody>
                {currentDocs.map((doc) => {
                  const student = students.find(
                    (s) => s.id === doc.studentId,
                  );
                  const daysLeft = getDaysUntil(doc.expiryDate);

                  if (!student) return null;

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
                            navigate(`/students/${student.id}`);
                          }}
                        >
                          <div className="text-sm text-[#0052CC] hover:underline">
                            {student.name}
                          </div>
                          <div className="text-xs text-[#5E6C84]">
                            {student.curator}
                          </div>
                        </button>
                      </td>
                      <td className="py-3 px-4 text-sm text-[#172B4D]">
                        {doc.type}
                      </td>
                      <td className="py-3 px-4 text-sm text-[#5E6C84]">
                        {doc.expiryDate}
                      </td>
                      <td className="py-3 px-4">
                        <StatusBadge
                          status={doc.status}
                          size="sm"
                        />
                      </td>
                    </tr>
                  );
                })}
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
        totalItems={filteredDocs.length}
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