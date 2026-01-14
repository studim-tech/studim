import { useState } from 'react';
import { Link, useLocation } from 'react-router-dom';
import { 
  CheckSquare, 
  User, 
  LogOut,
  Menu,
  X
} from 'lucide-react';
import { Avatar, AvatarFallback } from '../../shared/avatar';
import { StudentGuard } from './auth-guard';
import { useCurrentUser, useLogout, UserRole } from '../../shared/api/users';
import { ParentRegistration } from '../../features/parent-panel/parent-registration';

interface ParentLayoutProps {
  children: React.ReactNode;
}

const navItems = [
  { icon: CheckSquare, label: 'Мій чекліст', path: '/parent/checklist' },
  { icon: User, label: 'Профіль', path: '/parent/profile' },
];

export function ParentLayout({ children }: ParentLayoutProps) {
  const location = useLocation();
  const [mobileMenuOpen, setMobileMenuOpen] = useState(false);
  const { data: user } = useCurrentUser();
  const logout = useLogout();

  const handleLogout = () => {
    logout.mutate();
  };

  // Get user display info
  const displayName = user?.student 
    ? `${user.student.firstName} ${user.student.lastName}`.trim()
    : user?.email.split('@')[0] || '';
  
  const userEmail = user?.email || '';
  
  const roleLabel = user?.role === UserRole.Student ? 'Студент' : '';

  const getInitials = (name: string) => {
    const parts = name.split(' ');
    return parts.length >= 2 ? `${parts[0][0]}${parts[1][0]}`.toUpperCase() : name.substring(0, 2).toUpperCase();
  };

  const initials = user?.student 
    ? `${user.student.firstName?.[0] || ''}${user.student.lastName?.[0] || ''}`.toUpperCase()
    : user?.email.slice(0, 2).toUpperCase() || '';

  // Show registration form if student profile is not created yet
  if (user && user.role === UserRole.Student && !user.student) {
    return (
      <StudentGuard>
        <ParentRegistration />
      </StudentGuard>
    );
  }

  return (
    <StudentGuard>
    <div className="flex h-screen bg-[#F4F5F7]">
      {/* Side Navigation - matching admin sidebar */}
      <aside className="w-60 bg-white flex flex-col border-r border-gray-300 hidden lg:flex">
        <div className="p-5 border-b border-gray-300">
          <h1 className="text-[#172B4D] uppercase tracking-wide text-sm">
            Studim
          </h1>
          <p className="text-[#5E6C84] text-xs mt-1 uppercase tracking-wide">
            Портал для батьків
          </p>
        </div>

        <nav className="flex-1 py-3">
          <ul className="space-y-0">
            {navItems.map((item) => {
              const Icon = item.icon;
              const isActive = location.pathname === item.path;
              
              return (
                <li key={item.path}>
                  <Link
                    to={item.path}
                    className={`w-full flex items-center gap-3 px-5 py-2 text-sm transition-colors border-l-2 ${
                      isActive
                        ? 'bg-[#DEEBFF] text-[#0052CC] border-[#0052CC]'
                        : 'text-[#172B4D] border-transparent hover:bg-[#F4F5F7]'
                    }`}
                  >
                    <Icon className="w-4 h-4" />
                    <span>{item.label}</span>
                  </Link>
                </li>
              );
            })}
          </ul>
        </nav>

        <div className="p-5 border-t border-gray-300">
          <div className="text-xs text-[#5E6C84]">
            © 2025 Studim
          </div>
        </div>
      </aside>

      <div className="flex-1 flex flex-col overflow-hidden">
        {/* Top Bar - matching admin topbar */}
        <header className="h-14 bg-white border-b border-gray-300 px-6 flex items-center justify-between">
          {/* Mobile menu button */}
          <button
            onClick={() => setMobileMenuOpen(!mobileMenuOpen)}
            className="lg:hidden p-2 hover:bg-[#F4F5F7] rounded-md"
          >
            {mobileMenuOpen ? <X className="w-5 h-5" /> : <Menu className="w-5 h-5" />}
          </button>

          {/* Student info - center on desktop */}
          <div className="flex-1 flex items-center justify-center">
            <div className="flex flex-col items-center">
            </div>
          </div>

          {/* Right side - matching admin pattern */}
          <div className="flex items-center gap-3">
            <div className="flex items-center gap-3 pl-3 border-l border-gray-300">
              <div className="text-right">
                <div className="text-xs text-[#172B4D]">{displayName}</div>
                <div className="text-xs text-[#5E6C84]">{roleLabel}</div>
              </div>
              <Avatar className="w-8 h-8">
                <AvatarFallback className="bg-[#0052CC] text-white text-xs">
                  {initials}
                </AvatarFallback>
              </Avatar>
              <button
                onClick={handleLogout}
                className="p-2 text-[#5E6C84] hover:text-[#172B4D] hover:bg-gray-100 rounded-md transition-colors"
                title="Вийти"
              >
                <LogOut className="w-4 h-4" />
              </button>
            </div>
          </div>
        </header>

        {/* Mobile Navigation */}
        {mobileMenuOpen && (
          <div className="lg:hidden absolute top-14 left-0 right-0 bg-white border-b border-gray-300 z-50 shadow-lg">
            <nav className="py-2">
              {navItems.map((item) => {
                const Icon = item.icon;
                const isActive = location.pathname === item.path;
                
                return (
                  <Link
                    key={item.path}
                    to={item.path}
                    onClick={() => setMobileMenuOpen(false)}
                    className={`flex items-center gap-3 px-6 py-3 text-sm transition-colors ${
                      isActive
                        ? 'bg-[#DEEBFF] text-[#0052CC]'
                        : 'text-[#172B4D] hover:bg-[#F4F5F7]'
                    }`}
                  >
                    <Icon className="w-4 h-4" />
                    <span>{item.label}</span>
                  </Link>
                );
              })}
            </nav>
          </div>
        )}

        {/* Main Content */}
        <main className="flex-1 overflow-y-auto">
          {children}
        </main>
      </div>
    </div>
    </StudentGuard>
  );
}