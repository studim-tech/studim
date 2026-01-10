import { useQuery, useMutation, useQueryClient } from "@tanstack/react-query";
import { studentsApi, GetStudentsParams } from "./api";
import {
  UpdateStudentRequest,
  UpdateStudentStatusRequest,
  CreateAddressRequest,
} from "./types";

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

// Address hooks
export function useStudentAddresses(studentId: number) {
  return useQuery({
    ...studentsApi.getStudentAddressesQueryOptions(studentId),
  });
}

export function useCreateStudentAddress() {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: ({
      studentId,
      data,
    }: {
      studentId: number;
      data: CreateAddressRequest;
    }) => studentsApi.createStudentAddress(studentId, data),
    async onSettled(_data, _error, variables) {
      await queryClient.invalidateQueries({
        queryKey: [studentsApi.baseKey, "addresses", variables.studentId],
      });
    },
  });
}
