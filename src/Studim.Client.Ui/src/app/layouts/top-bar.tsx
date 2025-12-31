import { Search, Bell, User, Wifi, WifiOff, Loader2 } from 'lucide-react';
import { Avatar, AvatarFallback } from '../../shared/avatar';

export function TopBar() {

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
        <div className="flex items-center gap-3 pl-3 border-l border-gray-300">
          <div className="text-right">
            <div className="text-xs text-[#172B4D]">Maria Kovalenko</div>
            <div className="text-xs text-[#5E6C84]">Admin</div>
          </div>
          <Avatar className="w-8 h-8">
            <AvatarFallback className="bg-[#0052CC] text-white text-xs">MK</AvatarFallback>
          </Avatar>
        </div>
      </div>
    </div>
  );
}