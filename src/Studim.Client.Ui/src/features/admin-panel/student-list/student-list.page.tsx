import { useState, useEffect, useRef } from 'react';
import { useNavigate } from 'react-router-dom';
import { Plus, Loader2, Search} from 'lucide-react';
import { Button } from '../../../shared/button';
import { Card, CardContent } from '../../../shared/card';
import { useStudents, getStudentFullName } from '../../../shared/api/students';
import { AddStudentModal } from './add-student-modal';
import { Pagination } from '../../../shared/pagination';
import { ErrorCard } from '../../../shared/error-card';
import { SearchBar } from './search-bar';
import { StudentTable } from './student-table';
import { useDebouncedValue } from './useDebouncedValue';

export function StudentList() {
  const navigate = useNavigate();
  const [searchQuery, setSearchQuery] = useState('');
  const [showAddModal, setShowAddModal] = useState(false);
  const [currentPage, setCurrentPage] = useState(1);
  const [itemsPerPage, setItemsPerPage] = useState(10);
  const containerRef = useRef<HTMLDivElement>(null);
  const tableRef = useRef<HTMLTableElement>(null);

  const debouncedSearch = useDebouncedValue(searchQuery, 300);


  // Fetch students from API
    // Build filter in the format expected by backend: field:operator:value
  const buildSearchFilter = (search: string): string | undefined => {
    if (!search.trim()) return undefined;
    // Search by firstName (you can also combine multiple filters if backend supports)
    return `firstName:contains:${search.trim()}`;
  };

  const {
    data: studentsResponse,
    isLoading,
    isFetching,
    isError,
    error,
    refetch
  } = useStudents({
    page: currentPage,
    limit: itemsPerPage,
    filter: buildSearchFilter(debouncedSearch)
  });

  // Dynamic items per page calculation
  useEffect(() => {
    const calculateItemsPerPage = () => {
      if (!containerRef.current || !tableRef.current) return;

      const windowHeight = window.innerHeight;
      const containerTop = containerRef.current.getBoundingClientRect().top;
      const tableHeaderHeight = 45;
      const rowHeight = 65;
      const paginationHeight = 60;
      const bottomPadding = 24;

      const availableHeight = windowHeight - containerTop - tableHeaderHeight - paginationHeight - bottomPadding;
      const calculatedItems = Math.floor(availableHeight / rowHeight);

      const newItemsPerPage = Math.max(5, Math.min(25, calculatedItems));
      setItemsPerPage(newItemsPerPage);
    };

    calculateItemsPerPage();
    window.addEventListener('resize', calculateItemsPerPage);

    return () => window.removeEventListener('resize', calculateItemsPerPage);
  }, []);


  useEffect(() => {
    setCurrentPage(1);
  }, [debouncedSearch]);

  const students = studentsResponse?.items ?? [];
  const pagination = studentsResponse?.pagination;

  // Local filtering while waiting for server response
  const localFilteredStudents = searchQuery.trim()
    ? students.filter((student) => {
        const query = searchQuery.toLowerCase();
        return (
          student.user.email.toLowerCase().includes(query) ||
          student.firstName.toLowerCase().includes(query) ||
          student.lastName.toLowerCase().includes(query) ||
          student.phoneNumber.toLowerCase().includes(query)
        );
      })
    : students;

  // Use local filtered results while fetching, server results when ready
  const displayStudents = isFetching && !isLoading ? localFilteredStudents : students;

  const totalItems = pagination?.total ?? displayStudents.length;
  const totalPages = pagination?.totalPages ?? Math.ceil(displayStudents.length / itemsPerPage);

  // Loading state (only for initial load)
  if (isLoading) {
    return (
      <div className="p-6 flex items-center justify-center min-h-[400px]">
        <div className="flex flex-col items-center gap-3">
          <Loader2 className="w-8 h-8 animate-spin text-[#0052CC]" />
          <p className="text-[#5E6C84] text-sm">Завантаження студентів...</p>
        </div>
      </div>
    );
  }

  // Error state
  if (isError) {
    return <ErrorCard error={error instanceof Error ? error : null} refetch={refetch} />;
  }

  return (
    <div className="p-6" ref={containerRef}>
      <div className="flex items-center justify-between mb-6">
        <div>
          <h1 className="text-[#172B4D] text-xl">Студенти</h1>
          <p className="text-[#5E6C84] mt-1 text-sm">{totalItems} студентів знайдено</p>
        </div>
        <Button className="bg-[#0052CC] hover:bg-[#0747A6] text-white text-sm px-4 py-2" onClick={() => setShowAddModal(true)}>
          <Plus className="w-4 h-4 mr-2" />
          Додати студента
        </Button>
      </div>

     <SearchBar searchQuery={searchQuery} setSearchQuery={setSearchQuery} />

      {/* Show subtle loading indicator while fetching new results */}
      {isFetching && !isLoading && (
        <div className="text-sm text-gray-500 animate-pulse">Оновлення...</div>
      )}

      <StudentTable 
        students={displayStudents} 
        onRowClick={(id) => navigate(`/students/${id}`)} 
      />

      {/* Pagination */}
      <Pagination
        currentPage={currentPage}
        totalPages={totalPages}
        onPageChange={setCurrentPage}
        itemsPerPage={itemsPerPage}
        totalItems={totalItems}
      />

      {/* Add Student Modal */}
      <AddStudentModal 
        open={showAddModal} 
        onClose={() => setShowAddModal(false)} 
        onSuccess={() => refetch()}
      />
    </div>
  );
}