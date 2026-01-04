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

interface AddAddressModalProps {
  isOpen: boolean;
  onClose: () => void;
  onAdd: (addressData: any) => void;
  studentName: string;
  studentId: string;
}

export function AddAddressModal({
  isOpen,
  onClose,
  onAdd,
  studentName,
  studentId,
}: AddAddressModalProps) {

  const [formData, setFormData] = useState({
    type: "Slovak" as "Slovak" | "Ukrainian" | "Other",
    street: "",
    city: "",
    postalCode: "",
    country: "Slovakia",
    dormName: "",
    validFrom: "",
    validTo: "",
  });

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    onAdd({
      ...formData,
      studentId,
      id: `a${Date.now()}`,
    });
    // Reset form
    setFormData({
      type: "Slovak",
      street: "",
      city: "",
      postalCode: "",
      country: "Slovakia",
      dormName: "",
      validFrom: "",
      validTo: "",
    });
    onClose();
  };

  const handleCancel = () => {
    setFormData({
      type: "Slovak",
      street: "",
      city: "",
      postalCode: "",
      country: "Slovakia",
      dormName: "",
      validFrom: "",
      validTo: "",
    });
    onClose();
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
              value={formData.type}
              onValueChange={(value: string) =>
                setFormData({
                  ...formData,
                  type: value as "Slovak" | "Ukrainian" | "Other",
                })
              }
            >
              <SelectTrigger className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D]">
                <SelectValue />
              </SelectTrigger>
              <SelectContent>
                <SelectItem value="Slovak">Словацька адреса</SelectItem>
                <SelectItem value="Ukrainian">Українська адреса</SelectItem>
                <SelectItem value="Other">Інша адреса</SelectItem>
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
                value={formData.postalCode}
                onChange={(e) =>
                  setFormData({ ...formData, postalCode: e.target.value })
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

          {formData.type === "Slovak" && (
            <div>
              <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                Назва гуртожитку (опціонально)
              </Label>
              <Input
                value={formData.dormName}
                onChange={(e) =>
                  setFormData({ ...formData, dormName: e.target.value })
                }
                placeholder="Назва гуртожитку"
                className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D]"
              />
            </div>
          )}

          <div className="grid grid-cols-2 gap-4">
            <div>
              <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                Дійсно з (опціонально)
              </Label>
              <Input
                type="date"
                value={formData.validFrom}
                onChange={(e) =>
                  setFormData({ ...formData, validFrom: e.target.value })
                }
                className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D]"
              />
            </div>
            <div>
              <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                Дійсно до (опціонально)
              </Label>
              <Input
                type="date"
                value={formData.validTo}
                onChange={(e) =>
                  setFormData({ ...formData, validTo: e.target.value })
                }
                className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D]"
              />
            </div>
          </div>

          <div className="flex justify-end gap-3 pt-4">
            <Button
              type="button"
              variant="outline"
              onClick={handleCancel}
              className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7]"
            >
              Скасувати
            </Button>
            <Button
              type="submit"
              className="bg-[#0052CC] hover:bg-[#0747A6] text-white"
            >
              Додати адресу
            </Button>
          </div>
        </form>
      </DialogContent>
    </Dialog>
  );
}