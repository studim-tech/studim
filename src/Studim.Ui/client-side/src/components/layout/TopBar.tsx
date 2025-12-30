import { Search, Bell, User } from 'lucide-react';
import { Input } from '../ui/input';
import { Button } from '../ui/button';
import { Avatar, AvatarFallback } from '../ui/avatar';

export function TopBar() {
  return (
    <header className="h-16 bg-white border-b border-neutral-200 flex items-center px-6 gap-4">
      <div className="flex-1 max-w-md">
        <div className="relative">
          <Search className="absolute left-3 top-1/2 -translate-y-1/2 w-4 h-4 text-neutral-400" />
          <Input
            type="search"
            placeholder="Search students, documents..."
            className="pl-9 bg-neutral-50 border-neutral-200"
          />
        </div>
      </div>
      
      <div className="flex items-center gap-3">
        <Button variant="ghost" size="icon" className="relative">
          <Bell className="w-5 h-5 text-neutral-600" />
          <span className="absolute top-1.5 right-1.5 w-2 h-2 bg-red-500 rounded-full"></span>
        </Button>
        
        <div className="flex items-center gap-3 pl-3 border-l border-neutral-200">
          <div className="text-right">
            <p className="text-sm text-neutral-900">Admin User</p>
            <p className="text-xs text-neutral-500">Administrator</p>
          </div>
          <Avatar>
            <AvatarFallback className="bg-blue-100 text-blue-600">
              <User className="w-4 h-4" />
            </AvatarFallback>
          </Avatar>
        </div>
      </div>
    </header>
  );
}
