import { useState, useEffect, useRef } from 'react';
import { useNavigate } from 'react-router-dom';
import { Plus, Loader2, AlertCircle } from 'lucide-react';
import { Button } from '../../../shared/button';
import { Card, CardContent } from '../../../shared/card';
import { useStudents, getStudentFullName } from '../../../shared/api/students';
import { AddStudentModal } from './add-student-modal';
import { Pagination } from '../../../shared/pagination';

export function StudentList() {
  const navigate = useNavigate();
  const [searchQuery, setSearchQuery] = useState('');
  const [showAddModal, setShowAddModal] = useState(false);
  const [currentPage, setCurrentPage] = useState(1);
  const [itemsPerPage, setItemsPerPage] = useState(10);
  const containerRef = useRef<HTMLDivElement>(null);
  const tableRef = useRef<HTMLTableElement>(null);

  // Fetch students from API
  const {
    data: studentsResponse,
    isLoading,
    isError,
    error,
    refetch
  } = useStudents({
    page: currentPage,
    limit: itemsPerPage,
    filter: searchQuery || undefined,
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

  // Reset to first page when search changes
  useEffect(() => {
    setCurrentPage(1);
  }, [searchQuery]);

  const students = studentsResponse?.items ?? [];
  const pagination = studentsResponse?.pagination;

  const totalItems = pagination?.total ?? students.length;
  const totalPages = pagination?.totalPages ?? Math.ceil(students.length / itemsPerPage);

  // Loading state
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
    return (
      <div className="p-6">
        <Card className="bg-white border border-red-200">
          <CardContent className="pt-6">
            <div className="flex flex-col items-center gap-3 text-center">
              <AlertCircle className="w-12 h-12 text-red-500" />
              <h2 className="text-lg font-medium text-[#172B4D]">Помилка завантаження</h2>
              <p className="text-[#5E6C84] text-sm max-w-md">
                {error instanceof Error ? error.message : 'Не вдалося завантажити студентів. Спробуйте пізніше.'}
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

      {/* Search Bar */}
      <Card className="mb-4 bg-white border border-[#DFE1E6]">
        <CardContent className="pt-5 pb-5">
          <div>
            <label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">Пошук</label>
            <input
              type="text"
              placeholder="Пошук за ім'ям, email..."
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
                  <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">ID</th>
                  <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">Ім'я студента</th>
                  <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">Email</th>
                </tr>
              </thead>
              <tbody>
                {students.length === 0 ? (
                  <tr>
                    <td colSpan={3} className="py-8 text-center text-[#5E6C84] text-sm">
                      Студентів не знайдено
                    </td>
                  </tr>
                ) : (
                  students.map(student => {
                    const fullName = getStudentFullName(student);
                    
                    return (
                      <tr 
                        key={student.id} 
                        className="border-b border-[#DFE1E6] hover:bg-[#F4F5F7] transition-colors cursor-pointer"
                        onClick={() => navigate(`/students/${student.id}`)}
                      >
                        <td className="py-3 px-4">
                          <span className="text-sm text-[#5E6C84]">#{student.id}</span>
                        </td>
                        <td className="py-3 px-4">
                          <div className="text-sm text-[#172B4D]">{fullName}</div>
                        </td>
                        <td className="py-3 px-4">
                          <div className="text-sm text-[#5E6C84]">{student.email}</div>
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