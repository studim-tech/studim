import { format, formatDistance, differenceInDays, isPast, addDays } from 'date-fns';

export const formatDate = (date: Date | string | undefined): string => {
  if (!date) return '-';
  const dateObj = typeof date === 'string' ? new Date(date) : date;
  return format(dateObj, 'MMM dd, yyyy');
};

export const formatDateTime = (date: Date | string | undefined): string => {
  if (!date) return '-';
  const dateObj = typeof date === 'string' ? new Date(date) : date;
  return format(dateObj, 'MMM dd, yyyy HH:mm');
};

export const formatRelativeTime = (date: Date | string): string => {
  const dateObj = typeof date === 'string' ? new Date(date) : date;
  return formatDistance(dateObj, new Date(), { addSuffix: true });
};

export const getDaysUntil = (date: Date | string | undefined): number | null => {
  if (!date) return null;
  const dateObj = typeof date === 'string' ? new Date(date) : date;
  return differenceInDays(dateObj, new Date());
};

export const formatDaysLeft = (date: Date | string | undefined): string => {
  const days = getDaysUntil(date);
  if (days === null) return '-';
  
  if (days < 0) return 'Expired';
  if (days === 0) return 'Today';
  if (days === 1) return '1 day left';
  return `${days} days left`;
};

export const isExpiringSoon = (date: Date | string | undefined, threshold = 30): boolean => {
  const days = getDaysUntil(date);
  return days !== null && days >= 0 && days <= threshold;
};

export const isExpired = (date: Date | string | undefined): boolean => {
  if (!date) return false;
  const dateObj = typeof date === 'string' ? new Date(date) : date;
  return isPast(dateObj);
};

export const getExpiryStatus = (date: Date | string | undefined): 'expired' | 'warning' | 'normal' | 'none' => {
  const days = getDaysUntil(date);
  if (days === null) return 'none';
  if (days < 0) return 'expired';
  if (days <= 7) return 'expired';
  if (days <= 30) return 'warning';
  return 'normal';
};
