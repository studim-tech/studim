import { useNavigate, useLocation } from 'react-router-dom';
import { Button } from '../shared/button';
import { Users, User } from 'lucide-react';

export function DevModeToggle() {
  const navigate = useNavigate();
  const location = useLocation();
  const isParentPortal = location.pathname.startsWith('/parent');

  if (location.pathname === '/parent/login') {
    return null; // Don't show on login page
  }

  return (
    <div className="fixed bottom-4 right-4 z-50">
      <Button
        onClick={() => navigate(isParentPortal ? '/' : '/parent/checklist')}
        className="bg-[#172B4D] hover:bg-[#0C1F36] text-white shadow-lg"
        size="sm"
      >
        {isParentPortal ? (
          <>
            <Users className="w-4 h-4 mr-2" />
            Адмін панель
          </>
        ) : (
          <>
            <User className="w-4 h-4 mr-2" />
            Портал батьків
          </>
        )}
      </Button>
    </div>
  );
}
