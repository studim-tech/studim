import { useState, useEffect, useRef } from 'react';
import { useNavigate } from 'react-router-dom';
import { Plus, Eye, Phone, AlertCircle, CheckCircle2 } from 'lucide-react';
import { Button } from '../../../shared/button';
import { Card, CardContent } from '../../../shared/card';
import { StatusBadge } from '../../../shared/status-badge';
import { students, slovakPhones, type Stage } from '../../../shared/api/mockData';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '../../../shared/select';
import { AddStudentModal } from './add-student-modal';
import { ColumnFilterDropdown } from '../../../shared/column-filter-dropdown';
import { Pagination } from '../../../shared/pagination';

export function StudentList() {
  const navigate = useNavigate();
  const [searchQuery, setSearchQuery] = useState('');
  const [showAddModal, setShowAddModal] = useState(false);
  const [currentPage, setCurrentPage] = useState(1);
  const [itemsPerPage, setItemsPerPage] = useState(10);
  const containerRef = useRef<HTMLDivElement>(null);
  const tableRef = useRef<HTMLTableElement>(null);

  // Dynamic items per page calculation
  useEffect(() => {
    const calculateItemsPerPage = () => {
      if (!containerRef.current || !tableRef.current) return;

      const windowHeight = window.innerHeight;
      const containerTop = containerRef.current.getBoundingClientRect().top;
      const tableHeaderHeight = 45;
      const rowHeight = 65; // Slightly larger for student rows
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
  
  // Multi-select filters
  const [selectedStages, setSelectedStages] = useState<string[]>([]);
  const [selectedCurators, setSelectedCurators] = useState<string[]>([]);
  const [selectedCities, setSelectedCities] = useState<string[]>([]);
  const [selectedUniversities, setSelectedUniversities] = useState<string[]>([]);
  const [selectedPrograms, setSelectedPrograms] = useState<string[]>([]);

  // Get unique values for filters
  const stages: Stage[] = [
    'ЗАЯВА',
    'ЗАРАХУВАННЯ',
    'ПЕРЕЇЗД',
    'ЛЕГАЛІЗАЦІЯ',
    'АРХІВ'
  ];
  const curators = Array.from(new Set(students.map(s => s.curator))).sort();
  const cities = Array.from(new Set(students.map(s => s.city))).sort();
  const universities = Array.from(new Set(students.map(s => s.university))).sort();
  const programs = Array.from(new Set(students.map(s => s.program))).sort();

  const filteredStudents = students.filter(student => {
    // Stage filter
    if (selectedStages.length > 0 && !selectedStages.includes(student.stage)) return false;
    
    // Curator filter
    if (selectedCurators.length > 0 && !selectedCurators.includes(student.curator)) return false;
    
    // City filter
    if (selectedCities.length > 0 && !selectedCities.includes(student.city)) return false;
    
    // University filter
    if (selectedUniversities.length > 0 && !selectedUniversities.includes(student.university)) return false;
    
    // Program filter
    if (selectedPrograms.length > 0 && !selectedPrograms.includes(student.program)) return false;
    
    // Search query
    if (searchQuery && !student.name.toLowerCase().includes(searchQuery.toLowerCase()) &&
        !student.email.toLowerCase().includes(searchQuery.toLowerCase()) &&
        !student.phone.includes(searchQuery)) return false;
    
    return true;
  });

  const handleAddStudent = (email: string) => {
    console.log('Adding new student with email:', email);
    // Here you would typically send this to your backend
    // For now, just logging it
  };

  const totalPages = Math.ceil(filteredStudents.length / itemsPerPage);
  const currentStudents = filteredStudents.slice((currentPage - 1) * itemsPerPage, currentPage * itemsPerPage);

  return (
    <div className="p-6" ref={containerRef}>
      <div className="flex items-center justify-between mb-6">
        <div>
          <h1 className="text-[#172B4D] text-xl">Студенти</h1>
          <p className="text-[#5E6C84] mt-1 text-sm">{filteredStudents.length} студентів знайдено</p>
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
              placeholder="Пошук за ім'ям, email, телефоном..."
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
                  <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">Ім'я студента</th>
                  <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">
                    <div className="flex items-center">
                      Етап
                      <ColumnFilterDropdown
                        title="Етап"
                        options={stages}
                        selected={selectedStages}
                        onChange={setSelectedStages}
                      />
                    </div>
                  </th>
                  <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">
                    <div className="flex items-center">
                      Куратор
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
                      Місто / Університет / Спеціальність
                      <ColumnFilterDropdown
                        title="Місто"
                        options={cities}
                        selected={selectedCities}
                        onChange={setSelectedCities}
                      />
                    </div>
                  </th>
                  <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">Телефони</th>
                </tr>
              </thead>
              <tbody>
                {currentStudents.map(student => {
                  const slovakPhone = slovakPhones.find(p => p.id === student.slovakPhoneId);
                  
                  return (
                  <tr 
                    key={student.id} 
                    className="border-b border-[#DFE1E6] hover:bg-[#F4F5F7] transition-colors cursor-pointer"
                    onClick={() => navigate(`/students/${student.id}`)}
                  >
                    <td className="py-3 px-4">
                      <div>
                        <div className="text-sm text-[#172B4D]">{student.name}</div>
                        <div className="text-xs text-[#5E6C84]">{student.email}</div>
                      </div>
                    </td>
                    <td className="py-3 px-4">
                      <StatusBadge status={student.stage} size="sm" />
                    </td>
                    <td className="py-3 px-4">
                      <div className="flex items-center gap-2">
                        <div className="w-6 h-6 bg-[#0052CC] rounded-full flex items-center justify-center text-xs text-white">
                          {student.curatorAvatar}
                        </div>
                        <span className="text-sm text-[#172B4D]">{student.curator}</span>
                      </div>
                    </td>
                    <td className="py-3 px-4">
                      <div className="text-sm text-[#172B4D]">{student.city}</div>
                      <div className="text-xs text-[#5E6C84]">{student.university}</div>
                      <div className="text-xs text-[#5E6C84]">{student.program}</div>
                    </td>
                    <td className="py-3 px-4">
                      <div className="flex flex-col gap-1">
                        <div className="flex items-center gap-1.5">
                          <Phone className="w-3 h-3 text-[#5E6C84]" />
                          <span className="text-xs text-[#172B4D]">{student.phone}</span>
                        </div>
                        {slovakPhone && (
                          <div className="flex items-center gap-1.5">
                            <Phone className="w-3 h-3 text-[#36B37E]" />
                            <span className="text-xs text-[#36B37E]">{slovakPhone.number}</span>
                          </div>
                        )}
                      </div>
                    </td>
                  </tr>
                  );
                })}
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
        totalItems={filteredStudents.length}
      />

      {/* Add Student Modal */}
      <AddStudentModal 
        open={showAddModal} 
        onClose={() => setShowAddModal(false)} 
        onAdd={handleAddStudent}
      />
    </div>
  );
}