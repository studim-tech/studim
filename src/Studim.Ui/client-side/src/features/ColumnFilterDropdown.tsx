import { useState } from 'react';
import { Filter, X, Check } from 'lucide-react';
import { Button } from '../shared/button';
import {
  Popover,
  PopoverContent,
  PopoverTrigger,
} from '../shared/popover';

interface ColumnFilterDropdownProps {
  title: string;
  options: string[];
  selected: string[];
  onChange: (values: string[]) => void;
}

export function ColumnFilterDropdown({ 
  title, 
  options, 
  selected, 
  onChange 
}: ColumnFilterDropdownProps) {
  const [open, setOpen] = useState(false);
  const [searchQuery, setSearchQuery] = useState('');

  const filteredOptions = options.filter(option =>
    option.toLowerCase().includes(searchQuery.toLowerCase())
  );

  const toggleOption = (option: string) => {
    if (selected.includes(option)) {
      onChange(selected.filter(v => v !== option));
    } else {
      onChange([...selected, option]);
    }
  };

  const clearAll = () => {
    onChange([]);
    setSearchQuery('');
  };

  const selectAll = () => {
    onChange([...options]);
  };

  const hasActiveFilters = selected.length > 0 && selected.length < options.length;

  return (
    <Popover open={open} onOpenChange={setOpen}>
      <PopoverTrigger asChild>
        <button 
          className={`ml-1.5 p-0.5 rounded hover:bg-[#DFE1E6] transition-colors relative ${
            hasActiveFilters ? 'text-[#0052CC]' : 'text-[#5E6C84]'
          }`}
          onClick={(e) => {
            e.stopPropagation();
            setOpen(!open);
          }}
        >
          <Filter className="w-3.5 h-3.5" />
          {hasActiveFilters && (
            <span className="absolute -top-0.5 -right-0.5 w-1.5 h-1.5 bg-[#0052CC] rounded-full" />
          )}
        </button>
      </PopoverTrigger>
      <PopoverContent 
        className="w-[280px] p-0 bg-white border border-[#DFE1E6] rounded-md shadow-lg"
        align="start"
        onClick={(e) => e.stopPropagation()}
      >
        {/* Header */}
        <div className="px-3 py-2 border-b border-[#DFE1E6] flex items-center justify-between">
          <span className="text-sm text-[#172B4D]">Фільтр: {title}</span>
          {hasActiveFilters && (
            <button
              onClick={clearAll}
              className="text-xs text-[#0052CC] hover:text-[#0747A6] flex items-center gap-1"
            >
              <X className="w-3 h-3" />
              Очистити
            </button>
          )}
        </div>

        {/* Search */}
        {options.length > 5 && (
          <div className="p-2 border-b border-[#DFE1E6]">
            <input
              type="text"
              placeholder="Пошук..."
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              className="w-full px-2 py-1.5 text-sm bg-[#FAFBFC] border border-[#DFE1E6] rounded text-[#172B4D] placeholder-[#5E6C84] focus:outline-none focus:bg-white focus:border-[#0052CC]"
              onClick={(e) => e.stopPropagation()}
            />
          </div>
        )}

        {/* Options List */}
        <div className="max-h-[280px] overflow-y-auto">
          {/* Select All Option */}
          <label
            className="flex items-center gap-2 px-3 py-2 hover:bg-[#F4F5F7] cursor-pointer transition-colors border-b border-[#DFE1E6]"
            onClick={(e) => e.stopPropagation()}
          >
            <div className="relative flex items-center">
              <input
                type="checkbox"
                checked={selected.length === options.length}
                onChange={() => {
                  if (selected.length === options.length) {
                    clearAll();
                  } else {
                    selectAll();
                  }
                }}
                className="w-4 h-4 rounded border-[#DFE1E6] text-[#0052CC] focus:ring-[#0052CC] focus:ring-offset-0 cursor-pointer"
                onClick={(e) => e.stopPropagation()}
              />
            </div>
            <span className="text-sm text-[#172B4D]">Усі</span>
          </label>

          {filteredOptions.length === 0 ? (
            <div className="px-3 py-6 text-center text-sm text-[#5E6C84]">
              Нічого не знайдено
            </div>
          ) : (
            filteredOptions.map((option) => (
              <label
                key={option}
                className="flex items-center gap-2 px-3 py-2 hover:bg-[#F4F5F7] cursor-pointer transition-colors"
                onClick={(e) => e.stopPropagation()}
              >
                <div className="relative flex items-center">
                  <input
                    type="checkbox"
                    checked={selected.includes(option)}
                    onChange={() => toggleOption(option)}
                    className="w-4 h-4 rounded border-[#DFE1E6] text-[#0052CC] focus:ring-[#0052CC] focus:ring-offset-0 cursor-pointer"
                    onClick={(e) => e.stopPropagation()}
                  />
                </div>
                <span className="text-sm text-[#172B4D]">{option}</span>
              </label>
            ))
          )}
        </div>

        {/* Footer */}
        <div className="px-3 py-2 border-t border-[#DFE1E6] flex items-center justify-between bg-[#FAFBFC]">
          <span className="text-xs text-[#5E6C84]">
            {selected.length === options.length 
              ? `Усі (${options.length})`
              : `Обрано: ${selected.length} з ${options.length}`
            }
          </span>
          <Button
            onClick={() => setOpen(false)}
            className="h-7 px-3 text-xs bg-[#0052CC] hover:bg-[#0747A6] text-white"
          >
            Застосувати
          </Button>
        </div>
      </PopoverContent>
    </Popover>
  );
}