// Common API types - pagination and shared interfaces

export enum SortDirection {
  Asc = "Asc",
  Desc = "Desc",
}

export interface PaginationMeta {
  total: number;
  page: number;
  limit: number;
  totalPages: number;
  orderBy?: Record<string, SortDirection>;
  hasNextPage: boolean;
  hasPreviousPage: boolean;
}

export interface PaginatedResponse<T> {
  items: T[];
  pagination: PaginationMeta;
}

export interface PaginationParams {
  page?: number;
  limit?: number;
  orderBy?: string;
  filter?: string;
  search?: string;
}
