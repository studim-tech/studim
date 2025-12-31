import { HashRouter, Routes, Route, Navigate } from 'react-router-dom';
import { AdminLayout } from './features/AdminLayout';
import { StudentList } from './features/pages/StudentList';
import { StudentDetail } from './features/pages/StudentDetail';
import { ExpiringDocuments } from './features/pages/ExpiringDocuments';
import { DocumentDetailPage } from './features/pages/DocumentDetailPage';
import { ParentLayout } from './features/ParentLayout';
import { ParentLoginPage } from './features/pages/ParentLoginPage';
import { ParentChecklistPage } from './features/pages/ParentChecklistPage';
import { ParentProfilePage } from './features/pages/ParentProfilePage';
import { DevModeToggle } from './features/DevModeToggle';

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