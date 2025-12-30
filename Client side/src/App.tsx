import { useState } from 'react';
import { HashRouter, Routes, Route, Navigate } from 'react-router-dom';
import { Sidebar } from './components/Sidebar';
import { TopBar } from './components/TopBar';
import { StudentList } from './components/pages/StudentList';
import { StudentDetail } from './components/pages/StudentDetail';
import { ExpiringDocuments } from './components/pages/ExpiringDocuments';
import { DocumentDetailPage } from './components/pages/DocumentDetailPage';
import { ParentLayout } from './components/ParentLayout';
import { ParentLoginPage } from './components/pages/ParentLoginPage';
import { ParentChecklistPage } from './components/pages/ParentChecklistPage';
import { ParentProfilePage } from './components/pages/ParentProfilePage';
import { DevModeToggle } from './components/DevModeToggle';

// Admin App Component
function AdminApp() {
  const [currentPage, setCurrentPage] = useState<string>('students');
  const [selectedStudentId, setSelectedStudentId] = useState<string | null>(null);
  const [selectedDocumentId, setSelectedDocumentId] = useState<string | null>(null);

  const renderPage = () => {
    switch (currentPage) {
      case 'students':
        return <StudentList onViewStudent={(id) => {
          setSelectedStudentId(id);
          setCurrentPage('student-detail');
        }} />;
      case 'student-detail':
        return <StudentDetail 
          studentId={selectedStudentId} 
          onBack={() => setCurrentPage('students')}
          onViewDocument={(docId) => {
            setSelectedDocumentId(docId);
            setCurrentPage('document-detail');
          }}
        />;
      case 'expiring-documents':
        return <ExpiringDocuments 
          onViewStudent={(id) => {
            setSelectedStudentId(id);
            setCurrentPage('student-detail');
          }}
          onViewDocument={(docId) => {
            setSelectedDocumentId(docId);
            setCurrentPage('document-detail');
          }}
        />;
      case 'document-detail':
        return <DocumentDetailPage
          documentId={selectedDocumentId}
          onNavigateToStudent={(id) => {
            setSelectedStudentId(id);
            setCurrentPage('student-detail');
          }}
          onBack={() => setCurrentPage('expiring-documents')}
        />;
      default:
        return <StudentList onViewStudent={(id) => {
          setSelectedStudentId(id);
          setCurrentPage('student-detail');
        }} />;
    }
  };

  return (
    <div className="flex h-screen bg-[#F4F5F7]">
      <Sidebar currentPage={currentPage} onNavigate={setCurrentPage} />
      <div className="flex-1 flex flex-col overflow-hidden">
        <TopBar />
        <main className="flex-1 overflow-y-auto">
          {renderPage()}
        </main>
      </div>
    </div>
  );
}

export default function App() {
  return (
    <HashRouter>
      <Routes>
        {/* Admin Routes */}
        <Route path="/" element={<AdminApp />} />
        
        {/* Parent Portal Routes */}
        <Route path="/parent/login" element={<ParentLoginPage />} />
        <Route path="/parent" element={<ParentLayout><ParentChecklistPage /></ParentLayout>}>
          <Route index element={<Navigate to="/parent/checklist" replace />} />
        </Route>
        <Route path="/parent/checklist" element={<ParentLayout><ParentChecklistPage /></ParentLayout>} />
        <Route path="/parent/profile" element={<ParentLayout><ParentProfilePage /></ParentLayout>} />
      </Routes>
      <DevModeToggle />
    </HashRouter>
  );
}