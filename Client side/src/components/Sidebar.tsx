import {
  LayoutDashboard,
  Users,
  FileText,
  Calendar,
  Phone,
  AlertCircle,
} from "lucide-react";

interface SidebarProps {
  currentPage: string;
  onNavigate: (page: string) => void;
}

export function Sidebar({
  currentPage,
  onNavigate,
}: SidebarProps) {
  const menuItems = [
    { id: "students", label: "Студенти", icon: Users },
    {
      id: "expiring-documents",
      label: "Документи",
      icon: AlertCircle,
    },
  ];

  return (
    <div className="w-60 bg-white flex flex-col border-r border-gray-300">
      <div className="p-5 border-b border-gray-300">
        <h1 className="text-[#172B4D] uppercase tracking-wide text-sm">
          Studim CRM
        </h1>
        <p className="text-[#5E6C84] text-xs mt-1 uppercase tracking-wide">
          Управління студентами
        </p>
      </div>

      <nav className="flex-1 py-3">
        <ul className="space-y-0">
          {menuItems.map((item) => {
            const Icon = item.icon;
            const isActive =
              currentPage === item.id ||
              (currentPage === "student-detail" &&
                item.id === "students");
            return (
              <li key={item.id}>
                <button
                  onClick={() => onNavigate(item.id)}
                  className={`w-full flex items-center gap-3 px-5 py-2 text-sm transition-colors border-l-2 ${
                    isActive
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
  );
}