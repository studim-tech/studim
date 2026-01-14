import { Outlet, useLocation, useNavigate } from 'react-router-dom';
import { Users, AlertCircle } from "lucide-react";
import { TopBar } from './top-bar';
import { CuratorGuard } from './auth-guard';
import { useHealthCheck } from "../../hooks/useHealthCheck";
import { useCurrentUser, UserRole } from '../../shared/api/users';
import { AdminRegistration } from '../../features/admin-panel/admin-registration';

const menuItems = [
  { id: "/", path: "/", label: "Студенти", icon: Users },
  { id: "/documents", path: "/documents", label: "Документи", icon: AlertCircle },
];

export function AdminLayout() {
  const { isHealthy, isLoading, error } = useHealthCheck();
  const { data: user } = useCurrentUser();
  
  const location = useLocation();
  const navigate = useNavigate();

  const isActive = (path: string) => {
    if (path === "/") {
      return location.pathname === "/" || location.pathname.startsWith("/students");
    }
    return location.pathname.startsWith(path);
  };

  // Show registration form if admin profile is not created yet
  if (user && user.role === UserRole.Curator && !user.curator) {
    return (
      <CuratorGuard>
        <AdminRegistration />
      </CuratorGuard>
    );
  }

  return (
    <CuratorGuard>
      <div className="flex h-screen bg-[#F4F5F7]">
      {/* Sidebar */}
      <div className="w-60 bg-white flex flex-col border-r border-gray-300">
        <div className="p-5 border-b border-gray-300">
          <h1 className="text-[#172B4D] uppercase tracking-wide text-sm">
            Studim CRM
          </h1>
          <p className="text-[#5E6C84] text-xs mt-1 uppercase tracking-wide">
            Управління студентами
          </p>
          
            <div className="mt-3">
              {isLoading && (
                  <span className="text-xs text-[#0052CC]">Перевірка стану...</span>
              )}
              {!isLoading && isHealthy && (
                  <span className="text-xs text-green-600">Система працює нормально</span>
              )}
              {!isLoading && error && (
                  <span className="text-xs text-red-600">Проблеми з підключенням до сервера</span>
              )}
            </div>
        </div>

        <nav className="flex-1 py-3">
          <ul className="space-y-0">
            {menuItems.map((item) => {
              const Icon = item.icon;
              const active = isActive(item.path);
              return (
                <li key={item.id}>
                  <button
                    onClick={() => navigate(item.path)}
                    className={`w-full flex items-center gap-3 px-5 py-2 text-sm transition-colors border-l-2 ${
                      active
                        ? "bg-[#DEEBFF] text-[#0052CC] border-[#0052CC]"
                        : "text-[#172B4D] border-transparent hover:bg-[#F4F5F7]"
                    }`}
                  >
                    <Icon className="w-4 h-4" />
                    <span>{item.label}</span>
                  </button>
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
      </div>

      {/* Main Content */}
      <div className="flex-1 flex flex-col overflow-hidden">
        <TopBar />
        <main className="flex-1 overflow-y-auto">
          <Outlet />
        </main>
      </div>
    </div>
    </CuratorGuard>
  );
}
