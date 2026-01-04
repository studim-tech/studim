import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { studentsApi, GetStudentsParams } from "./api";
import { UpdateStudentRequest, UpdateStudentStatusRequest } from "./types";

export function useStudents(params?: GetStudentsParams) {
  return useQuery({
    ...studentsApi.getStudentsQueryOptions(params),
  });
}

export function useStudent(id: number) {
  return useQuery({
    ...studentsApi.getStudentQueryOptions(id),
  });
}

export function useStudentDocuments(studentId: number) {
  return useQuery({
    ...studentsApi.getStudentDocumentsQueryOptions(studentId),
  });
}

export function useAvailableStatuses(studentId: number) {
  return useQuery({
    ...studentsApi.getAvailableStatusesQueryOptions(studentId),
  });
}

export function useUpdateStudent() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({ id, data }: { id: number; data: UpdateStudentRequest }) =>
      studentsApi.updateStudent(id, data),
    async onSettled() {
      await queryClient.invalidateQueries({
        queryKey: [studentsApi.baseKey],
      });
    },
  });
}

export function useUpdateStudentStatus() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      id,
      data,
    }: {
      id: number;
      data: UpdateStudentStatusRequest;
    }) => studentsApi.updateStudentStatus(id, data),
    async onSettled() {
      await queryClient.invalidateQueries({
        queryKey: [studentsApi.baseKey],
      });
    },
  });
}
