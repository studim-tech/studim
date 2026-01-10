import { useState } from "react";
import {
  Dialog,
  DialogContent,
  DialogHeader,
  DialogTitle,
  DialogDescription,
} from "../../../shared/dialog";
import { Button } from "../../../shared/button";
import { Input } from "../../../shared/input";
import { Label } from "../../../shared/label";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "../../../shared/select";
import { useCreateStudentAddress, AddressType } from "../../../shared/api/students";
import { Loader2 } from "lucide-react";

interface AddAddressModalProps {
  isOpen: boolean;
  onClose: () => void;
  studentName: string;
  studentId: number;
}

const initialFormData = {
  type: AddressType.Slovak,
  street: "",
  city: "",
  state: "",
  zipCode: "",
  country: "Slovakia",
};

export function AddAddressModal({
  isOpen,
  onClose,
  studentName,
  studentId,
}: AddAddressModalProps) {
  const [formData, setFormData] = useState(initialFormData);
  const createAddress = useCreateStudentAddress();

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    createAddress.mutate(
      {
        studentId,
        data: formData,
      },
      {
        onSuccess: () => {
          setFormData(initialFormData);
          onClose();
        },
      }
    );
  };

  const handleCancel = () => {
    setFormData(initialFormData);
    onClose();
  };

  const handleTypeChange = (value: string) => {
    const type = Number(value) as AddressType;
    setFormData({
      ...formData,
      type,
      country: type === AddressType.Slovak ? "Slovakia" : type === AddressType.Ukrainian ? "Ukraine" : formData.country,
    });
  };

  return (
    <Dialog open={isOpen} onOpenChange={onClose}>
      <DialogContent className="bg-white border-[#DFE1E6] max-w-2xl">
        <DialogHeader>
          <DialogTitle className="text-[#172B4D]">
            Додати адресу для {studentName}
          </DialogTitle>
          <DialogDescription className="text-sm text-[#5E6C84]">
            Введіть деталі адреси, щоб додати її до профілю студента.
          </DialogDescription>
        </DialogHeader>
        <form onSubmit={handleSubmit} className="space-y-4">
          <div>
            <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
              Тип адреси
            </Label>
            <Select
              value={String(formData.type)}
              onValueChange={handleTypeChange}
            >
              <SelectTrigger className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D]">
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value={String(AddressType.Slovak)}>Словацька адреса</SelectItem>
                <SelectItem value={String(AddressType.Ukrainian)}>Українська адреса</SelectItem>
                <SelectItem value={String(AddressType.Other)}>Інша адреса</SelectItem>
              </SelectContent>
            </Select>
          </div>

          <div className="grid grid-cols-2 gap-4">
            <div>
              <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                Вулиця
              </Label>
              <Input
                value={formData.street}
                onChange={(e) =>
                  setFormData({ ...formData, street: e.target.value })
                }
                placeholder="Адреса вулиці"
                className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D]"
                required
              />
            </div>
            <div>
              <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                Місто
              </Label>
              <Input
                value={formData.city}
                onChange={(e) =>
                  setFormData({ ...formData, city: e.target.value })
                }
                placeholder="Місто"
                className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D]"
                required
              />
            </div>
          </div>

          <div className="grid grid-cols-2 gap-4">
            <div>
              <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                Поштовий індекс
              </Label>
              <Input
                value={formData.zipCode}
                onChange={(e) =>
                  setFormData({ ...formData, zipCode: e.target.value })
                }
                placeholder="Поштовий індекс"
                className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D]"
                required
              />
            </div>
            <div>
              <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                Країна
              </Label>
              <Input
                value={formData.country}
                onChange={(e) =>
                  setFormData({ ...formData, country: e.target.value })
                }
                placeholder="Країна"
                className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D]"
                required
              />
            </div>
          </div>

          <div>
            <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
              Область (опціонально)
            </Label>
            <Input
              value={formData.state}
              onChange={(e) =>
                setFormData({ ...formData, state: e.target.value })
              }
              placeholder="Область"
              className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D]"
            />
          </div>

          <div className="flex justify-end gap-3 pt-4">
            <Button
              type="button"
              variant="outline"
              onClick={handleCancel}
              disabled={createAddress.isPending}
              className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7]"
            >
              Скасувати
            </Button>
            <Button
              type="submit"
              disabled={createAddress.isPending}
              className="bg-[#0052CC] hover:bg-[#0747A6] text-white"
            >
              {createAddress.isPending ? (
                <>
                  <Loader2 className="w-4 h-4 mr-2 animate-spin" />
                  Додавання...
                </>
              ) : (
                "Додати адресу"
              )}
            </Button>
          </div>
        </form>
      </DialogContent>
    </Dialog>
  );
}