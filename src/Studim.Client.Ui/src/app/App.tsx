import { HashRouter, Routes, Route, Navigate } from 'react-router-dom';
import { AdminLayout } from './layouts/admin-layout';
import { StudentList } from '../features/admin-panel/student-list/student-list.page';
import { StudentDetail } from '../features/admin-panel/student-detail/student-detail.page';
import { ExpiringDocuments } from '../features/admin-panel/document-list/document-list.page';
import { DocumentDetailPage } from '../features/admin-panel/document-detail/document-detail.page';
import { ParentLayout } from './layouts/parent-layout';
import { ParentProfilePage } from '../features/parent-panel/parent-profile/parent-profile.page';
import { QueryProvider } from '../shared/api/query-provider';
import { ParentChecklistPage } from '../features/parent-panel/parent-checklist/parent-checklist.page';

export default function App() {
  return (
    <QueryProvider>
    <HashRouter>
      <Routes>
        {/* Admin Routes (Curator only) */}
        <Route element={<AdminLayout />}>
          <Route path="/" element={<StudentList />} />
          <Route path="/students/:studentId" element={<StudentDetail />} />
          <Route path="/documents" element={<ExpiringDocuments />} />
          <Route path="/documents/:documentId" element={<DocumentDetailPage />} />
        </Route>
        
        {/* Parent Portal Routes (Student only) */}
        <Route path="/parent" element={<Navigate to="/parent/checklist" replace />} />
        {/*<Route path="/parent/checklist" element={<ParentLayout><ParentChecklistPage /></ParentLayout>} />*/}
        <Route path="/parent/checklist" element={<ParentLayout><ParentChecklistPage /></ParentLayout>} />
        <Route path="/parent/profile" element={<ParentLayout><ParentProfilePage /></ParentLayout>} />
      </Routes>
    </HashRouter>
    </QueryProvider>
  );
}