import React from 'react';
import Card from '../ui/Card';
import { cn } from '../../utils/cn';

interface QuickStatCardProps {
  label: string;
  value: string | number;
  icon?: React.ReactNode;
  variant?: 'default' | 'success' | 'warning' | 'error';
  className?: string;
}

export const QuickStatCard: React.FC<QuickStatCardProps> = ({
  label,
  value,
  icon,
  variant = 'default',
  className,
}) => {
  const variantStyles = {
    default: 'text-gray-900',
    success: 'text-green-600',
    warning: 'text-yellow-600',
    error: 'text-red-600',
  };

  return (
    <Card className={cn('p-4', className)}>
      <div className="flex items-center justify-between">
        <div className="flex-1">
          <p className="text-sm text-gray-600 mb-1">{label}</p>
          <p className={cn('text-2xl font-bold', variantStyles[variant])}>{value}</p>
        </div>
        {icon && <div className="text-gray-400 ml-3">{icon}</div>}
      </div>
    </Card>
  );
};
