import { useState } from "react";
import { ChevronDown, Loader2 } from "lucide-react";
import { Button } from "../../../shared/button";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "../../../shared/select";
import {
  useAvailableStatuses,
  useUpdateStudentStatus,
} from "../../../shared/api/students";
import {
  StudentStatus,
  getStudentStatusLabel,
} from "../../../shared/api/students/types";

interface StatusDropdownProps {
  studentId: number;
  currentStatus?: StudentStatus;
}

export function StatusDropdown({ studentId, currentStatus }: StatusDropdownProps) {
  const [selectedStatus, setSelectedStatus] = useState<string>("");

  const { data, isLoading: isLoadingStatuses } = useAvailableStatuses(studentId);
  const updateStatusMutation = useUpdateStudentStatus();

  const availableStatuses = data?.availableStatuses ?? [];

  const handleStatusChange = (value: string) => {
    const status = parseInt(value, 10) as StudentStatus;
    setSelectedStatus(value);

    updateStatusMutation.mutate(
      {
        id: studentId,
        data: {
          status,
        },
      },
      {
        onSuccess: () => {
          setSelectedStatus("");
        },
        onError: () => {
          setSelectedStatus("");
        },
      }
    );
  };

  if (isLoadingStatuses) {
    return (
      <div className="flex items-center gap-2 text-sm text-[#5E6C84]">
        <Loader2 className="w-4 h-4 animate-spin" />
        <span>Завантаження...</span>
      </div>
    );
  }

  const currentStatusLabel =
    currentStatus !== undefined ? getStudentStatusLabel(currentStatus) : "—";

  if (availableStatuses.length === 0) {
    return (
      <div className="flex items-center gap-2">
        <span className="inline-flex items-center px-3 py-1.5 text-sm bg-[#F4F5F7] text-[#172B4D] border border-[#DFE1E6] rounded">
          {currentStatusLabel}
        </span>
      </div>
    );
  }

  return (
    <div className="flex items-center gap-2">
      <Select
        value={selectedStatus}
        onValueChange={handleStatusChange}
        disabled={updateStatusMutation.isPending}
      >
        <SelectTrigger className="w-[200px] bg-white border-[#DFE1E6] text-[#172B4D]">
          <SelectValue placeholder={currentStatusLabel} />
        </SelectTrigger>
        <SelectContent>
          {availableStatuses.map((status) => (
            <SelectItem key={status} value={String(status)}>
              {getStudentStatusLabel(status)}
            </SelectItem>
          ))}
        </SelectContent>
      </Select>
      {updateStatusMutation.isPending && (
        <Loader2 className="w-4 h-4 animate-spin text-[#0052CC]" />
      )}
      {updateStatusMutation.isError && (
        <span className="text-xs text-[#DE350B]">Помилка оновлення</span>
      )}
    </div>
  );
}
