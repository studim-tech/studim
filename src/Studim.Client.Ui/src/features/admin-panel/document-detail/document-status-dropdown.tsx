import { useState } from "react";
import { Loader2 } from "lucide-react";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "../../../shared/select";
import {
  useAvailableDocumentStates,
  useUpdateDocumentState,
} from "../../../shared/api/documents";
import {
  DocumentState,
  getDocumentStateLabel,
} from "../../../shared/api/documents/types";

interface DocumentStatusDropdownProps {
  documentId: number;
  currentState: DocumentState;
}

export function DocumentStatusDropdown({
  documentId,
  currentState,
}: DocumentStatusDropdownProps) {
  const [selectedState, setSelectedState] = useState<string>("");

  const { data, isLoading: isLoadingStates } =
    useAvailableDocumentStates(documentId);
  const updateStateMutation = useUpdateDocumentState();

  const availableStates = data?.states ?? [];

  const handleStateChange = (value: string) => {
    const state = parseInt(value, 10) as DocumentState;
    setSelectedState(value);

    updateStateMutation.mutate(
      {
        documentId,
        data: {
          state,
        },
      },
      {
        onSuccess: () => {
          setSelectedState("");
        },
        onError: () => {
          setSelectedState("");
        },
      }
    );
  };

  if (isLoadingStates) {
    return (
      <div className="flex items-center gap-2 text-sm text-[#5E6C84]">
        <Loader2 className="w-4 h-4 animate-spin" />
        <span>Завантаження...</span>
      </div>
    );
  }

  const currentStateLabel =
    currentState !== undefined ? getDocumentStateLabel(currentState) : "—";

  if (availableStates.length === 0) {
    return (
      <div className="flex items-center gap-2">
        <span className="inline-flex items-center px-3 py-1.5 text-sm bg-[#F4F5F7] text-[#172B4D] border border-[#DFE1E6] rounded">
          {currentStateLabel}
        </span>
      </div>
    );
  }

  return (
    <div className="flex items-center gap-2">
      <Select
        value={selectedState}
        onValueChange={handleStateChange}
        disabled={updateStateMutation.isPending}
      >
        <SelectTrigger className="w-[200px] bg-white border-[#DFE1E6] text-[#172B4D]">
          <SelectValue placeholder={currentStateLabel} />
        </SelectTrigger>
        <SelectContent>
          {availableStates.map((state) => (
            <SelectItem key={state} value={String(state)}>
              {getDocumentStateLabel(state)}
            </SelectItem>
          ))}
        </SelectContent>
      </Select>
      {updateStateMutation.isPending && (
        <Loader2 className="w-4 h-4 animate-spin text-[#0052CC]" />
      )}
      {updateStateMutation.isError && (
        <span className="text-xs text-[#DE350B]">Помилка оновлення</span>
      )}
    </div>
  );
}
