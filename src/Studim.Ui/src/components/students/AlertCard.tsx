import React from 'react';
import Card from '../ui/Card';
import { cn } from '../../utils/cn';

interface AlertCardProps {
  title: string;
  severity: 'error' | 'warning' | 'info';
  icon?: React.ReactNode;
  children: React.ReactNode;
  action?: {
    label: string;
    onClick: () => void;
  };
  className?: string;
}

export const AlertCard: React.FC<AlertCardProps> = ({
  title,
  severity,
  icon,
  children,
  action,
  className,
}) => {
  const severityStyles = {
    error: {
      border: 'border-l-4 border-red-500',
      bg: 'bg-red-50',
      titleColor: 'text-red-900',
      iconColor: 'text-red-500',
    },
    warning: {
      border: 'border-l-4 border-yellow-500',
      bg: 'bg-yellow-50',
      titleColor: 'text-yellow-900',
      iconColor: 'text-yellow-500',
    },
    info: {
      border: 'border-l-4 border-blue-500',
      bg: 'bg-blue-50',
      titleColor: 'text-blue-900',
      iconColor: 'text-blue-500',
    },
  };

  const styles = severityStyles[severity];

  return (
    <Card className={cn(styles.border, styles.bg, 'p-4', className)}>
      <div className="flex items-start gap-3">
        {icon && <div className={cn('flex-shrink-0 mt-0.5', styles.iconColor)}>{icon}</div>}
        
        <div className="flex-1">
          <h3 className={cn('font-semibold text-sm mb-1', styles.titleColor)}>{title}</h3>
          <div className="text-sm text-gray-700">{children}</div>
        </div>

        {action && (
          <button
            onClick={action.onClick}
            className="flex-shrink-0 text-sm font-medium text-blue-600 hover:text-blue-700 transition-colors"
          >
            {action.label} →
          </button>
        )}
      </div>
    </Card>
  );
};
