import { HashRouter, Routes, Route, Navigate } from 'react-router-dom';
import { AdminLayout } from './components/AdminLayout';
import { StudentList } from './components/pages/StudentList';
import { StudentDetail } from './components/pages/StudentDetail';
import { ExpiringDocuments } from './components/pages/ExpiringDocuments';
import { DocumentDetailPage } from './components/pages/DocumentDetailPage';
import { ParentLayout } from './components/ParentLayout';
import { ParentLoginPage } from './components/pages/ParentLoginPage';
import { ParentChecklistPage } from './components/pages/ParentChecklistPage';
import { ParentProfilePage } from './components/pages/ParentProfilePage';
import { DevModeToggle } from './components/DevModeToggle';

export default function App() {
  return (
    <HashRouter>
      <Routes>
        {/* Admin Routes */}
        <Route element={<AdminLayout />}>
          <Route path="/" element={<StudentList />} />
          <Route path="/students/:studentId" element={<StudentDetail />} />
          <Route path="/documents" element={<ExpiringDocuments />} />
          <Route path="/documents/:documentId" element={<DocumentDetailPage />} />
        </Route>
        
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