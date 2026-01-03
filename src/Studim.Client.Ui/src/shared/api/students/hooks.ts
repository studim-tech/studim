import { useQuery, UseQueryOptions } from "@tanstack/react-query";
import { studentsApi, GetStudentsParams } from "./api";
import { StudentResponse } from "./types";
import { PaginatedResponse } from "../types";

export const studentKeys = {
  all: ["students"] as const,
  lists: () => [...studentKeys.all, "list"] as const,
  list: (params?: GetStudentsParams) =>
    [...studentKeys.lists(), params] as const,
  details: () => [...studentKeys.all, "detail"] as const,
  detail: (id: number) => [...studentKeys.details(), id] as const,
};

export function useStudents(
  params?: GetStudentsParams,
  options?: Omit<
    UseQueryOptions<PaginatedResponse<StudentResponse>>,
    "queryKey" | "queryFn"
  >
) {
  return useQuery({
    queryKey: studentKeys.list(params),
    queryFn: () => studentsApi.getAll(params),
    ...options,
  });
}

export function useStudent(
  id: number,
  options?: Omit<UseQueryOptions<StudentResponse>, "queryKey" | "queryFn">
) {
  return useQuery({
    queryKey: studentKeys.detail(id),
    queryFn: () => studentsApi.getById(id),
    enabled: id > 0,
    ...options,
  });
}
