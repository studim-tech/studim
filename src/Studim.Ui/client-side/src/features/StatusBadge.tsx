import { Badge } from '../shared/badge';
import type { Stage, DocumentStatus, VisitStatus, PhoneStatus } from '../shared/api/mockData';

interface StatusBadgeProps {
  status: Stage | DocumentStatus | VisitStatus | PhoneStatus | string;
  size?: 'sm' | 'md';
}

export function StatusBadge({ status, size = 'md' }: StatusBadgeProps) {
  const getVariant = (status: string): 'default' | 'secondary' | 'destructive' | 'outline' => {
    return 'outline';
  };

  const getColor = (status: string): string => {
    // Stage colors
    if (status === 'ЗАЯВА') return 'bg-[#DFE1E6] text-[#5E6C84] border-[#DFE1E6]';
    if (status === 'ЗАРАХУВАННЯ') return 'bg-[#DEEBFF] text-[#0052CC] border-[#4C9AFF]';
    if (status === 'ПЕРЕЇЗД') return 'bg-[#FFF7D6] text-[#FF991F] border-[#FFAB00]';
    if (status === 'ЛЕГАЛІЗАЦІЯ') return 'bg-[#EAE6FF] text-[#5243AA] border-[#998DD9]';
    if (status === 'АРХІВ') return 'bg-[#F4F5F7] text-[#5E6C84] border-[#C1C7D0]';
    
    // Document status
    if (status === 'Завантажено') return 'bg-[#DFE1E6] text-[#5E6C84] border-[#C1C7D0]';
    if (status === 'Надіслано') return 'bg-[#DEEBFF] text-[#0052CC] border-[#4C9AFF]';
    if (status === 'Отримано') return 'bg-[#FFF7D6] text-[#FF991F] border-[#FFAB00]';
    if (status === 'Прийнято') return 'bg-[#E3FCEF] text-[#006644] border-[#57D9A3]';
    if (status === 'Відхилено') return 'bg-[#FFEBE6] text-[#DE350B] border-[#FF8F73]';
    
    // Visit status
    if (status === 'Отримав картку' || status === 'Пройшов') return 'bg-[#E3FCEF] text-[#006644] border-[#57D9A3]';
    if (status === 'Записаний') return 'bg-[#DEEBFF] text-[#0052CC] border-[#4C9AFF]';
    if (status === 'Був' || status === 'Чекаємо картку') return 'bg-[#FFF7D6] text-[#FF991F] border-[#FFAB00]';
    if (status === 'Скасовано' || status === 'Не пройшов') return 'bg-[#FFEBE6] text-[#DE350B] border-[#FF8F73]';
    
    // Phone status
    if (status === 'Призначений') return 'bg-[#E3FCEF] text-[#006644] border-[#57D9A3]';
    if (status === 'На складі') return 'bg-[#DEEBFF] text-[#0052CC] border-[#4C9AFF]';
    if (status === 'Втрачений' || status === 'Заблокований') return 'bg-[#FFEBE6] text-[#DE350B] border-[#FF8F73]';
    if (status === 'Неактивний') return 'bg-[#DFE1E6] text-[#172B4D] border-[#C1C7D0]';
    
    // Progress statuses
    if (status === 'Завершено') return 'bg-[#E3FCEF] text-[#006644] border-[#57D9A3]';
    if (status === 'В процесі') return 'bg-[#FFF7D6] text-[#FF991F] border-[#FFAB00]';
    if (status === 'Не почато') return 'bg-[#DFE1E6] text-[#5E6C84] border-[#C1C7D0]';
    
    return 'bg-[#DFE1E6] text-[#172B4D] border-[#C1C7D0]';
  };

  return (
    <Badge 
      variant={getVariant(status)} 
      className={`${getColor(status)} border rounded-md ${size === 'sm' ? 'text-xs px-2.5 py-1' : 'px-3 py-1.5 text-xs'}`}
    >
      {status}
    </Badge>
  );
}