import { Search, LogOut } from 'lucide-react';
import { Avatar, AvatarFallback } from '../../shared/avatar';
import { useCurrentUser, useLogout, UserRole } from '../../shared/api/users';

const API_URL = import.meta.env.VITE_API_URL || '';

function getUserDisplayName(user: ReturnType<typeof useCurrentUser>['data']): string {
  if (!user) return '';
  
  // Try to get name from student or curator profile
  if (user.student) {
    return `${user.student.firstName} ${user.student.lastName}`.trim();
  }
  if (user.curator) {
    return `${user.curator.firstName} ${user.curator.lastName}`.trim();
  }
  
  // Fallback to email (part before @)
  return user.email.split('@')[0];
}

function getUserInitials(user: ReturnType<typeof useCurrentUser>['data']): string {
  if (!user) return '';
  
  // Try to get initials from student or curator profile
  if (user.student) {
    const first = user.student.firstName?.[0] || '';
    const last = user.student.lastName?.[0] || '';
    return `${first}${last}`.toUpperCase();
  }
  if (user.curator) {
    const first = user.curator.firstName?.[0] || '';
    const last = user.curator.lastName?.[0] || '';
    return `${first}${last}`.toUpperCase();
  }
  
  // Fallback to first two letters of email
  return user.email.slice(0, 2).toUpperCase();
}

function getRoleLabel(role: UserRole): string {
  switch (role) {
    case UserRole.Student:
      return 'Студент';
    case UserRole.Curator:
      return 'Куратор';
    default:
      return '';
  }
}

export function TopBar() {
  const { data: user, isLoading } = useCurrentUser();
  const logout = useLogout();

  const handleGoogleLogin = () => {
    window.location.href = `${API_URL}/auth/google/login`;
  };

  const handleLogout = () => {
    logout.mutate();
  };

  const displayName = getUserDisplayName(user);
  const initials = getUserInitials(user);
  const roleLabel = user ? getRoleLabel(user.role) : '';

  return (
    <div className="h-14 bg-white border-b border-gray-300 px-6 flex items-center justify-between">
      <div className="flex-1 max-w-2xl">
        <div className="relative">
          <Search className="absolute left-2.5 top-1/2 -translate-y-1/2 w-4 h-4 text-[#5E6C84]" />
          <input
            type="text"
            placeholder="Search..."
            className="w-full pl-9 pr-3 py-1.5 bg-[#F4F5F7] border border-[#DFE1E6] rounded-md text-sm text-[#172B4D] placeholder-[#5E6C84] focus:outline-none focus:bg-white focus:border-[#0052CC] transition-colors"
          />
        </div>
      </div>
      
      <div className="flex items-center gap-3 ml-6">
        {!user && !isLoading && (
          <button
            onClick={handleGoogleLogin}
            className="flex items-center gap-2 px-4 py-2 bg-white border border-gray-300 rounded-md hover:bg-gray-50 transition-colors"
          >
            <svg className="w-4 h-4" viewBox="0 0 24 24">
              <path
                fill="#4285F4"
                d="M22.56 12.25c0-.78-.07-1.53-.2-2.25H12v4.26h5.92c-.26 1.37-1.04 2.53-2.21 3.31v2.77h3.57c2.08-1.92 3.28-4.74 3.28-8.09z"
              />
              <path
                fill="#34A853"
                d="M12 23c2.97 0 5.46-.98 7.28-2.66l-3.57-2.77c-.98.66-2.23 1.06-3.71 1.06-2.86 0-5.29-1.93-6.16-4.53H2.18v2.84C3.99 20.53 7.7 23 12 23z"
              />
              <path
                fill="#FBBC05"
                d="M5.84 14.09c-.22-.66-.35-1.36-.35-2.09s.13-1.43.35-2.09V7.07H2.18C1.43 8.55 1 10.22 1 12s.43 3.45 1.18 4.93l2.85-2.22.81-.62z"
              />
              <path
                fill="#EA4335"
                d="M12 5.38c1.62 0 3.06.56 4.21 1.64l3.15-3.15C17.45 2.09 14.97 1 12 1 7.7 1 3.99 3.47 2.18 7.07l3.66 2.84c.87-2.6 3.3-4.53 6.16-4.53z"
              />
            </svg>
            <span className="text-sm text-gray-700">Увійти з Google</span>
          </button>
        )}
        
        {user && (
          <div className="flex items-center gap-3 pl-3 border-l border-gray-300">
            <div className="text-right">
              <div className="text-xs text-[#172B4D]">{displayName}</div>
              <div className="text-xs text-[#5E6C84]">{roleLabel}</div>
            </div>
            <Avatar className="w-8 h-8">
              <AvatarFallback className="bg-[#0052CC] text-white text-xs">{initials}</AvatarFallback>
            </Avatar>
            <button
              onClick={handleLogout}
              className="p-2 text-[#5E6C84] hover:text-[#172B4D] hover:bg-gray-100 rounded-md transition-colors"
              title="Вийти"
            >
              <LogOut className="w-4 h-4" />
            </button>
          </div>
        )}

        {isLoading && (
          <div className="flex items-center gap-3 pl-3 border-l border-gray-300">
            <div className="animate-pulse">
              <div className="h-3 w-20 bg-gray-200 rounded mb-1"></div>
              <div className="h-3 w-12 bg-gray-200 rounded"></div>
            </div>
            <div className="w-8 h-8 bg-gray-200 rounded-full animate-pulse"></div>
          </div>
        )}
      </div>
    </div>
  );
}