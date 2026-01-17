import { ChevronRight, Edit, Save, X } from "lucide-react";
import { useNavigate } from "react-router-dom";
import { Card, CardContent, CardHeader, CardTitle } from "../../../shared/card";
import { Collapsible, CollapsibleContent, CollapsibleTrigger } from "../../../shared/collapsible";
import { Button } from "../../../shared/button";
import { Label } from "../../../shared/label";
import { Input } from "../../../shared/input";
import {
  Select,
  SelectContent,
  SelectItem,
  SelectTrigger,
  SelectValue,
} from "../../../shared/select";
import { useState } from "react";

// Stage labels mapping
const STAGE_LABELS: Record<string, string> = {
  application: "Підготовка",
  enrollment: "Зачислення",
  relocation: "Нострифікація",
  legalization: "Побут (ВНЖ)",
  archive: "Архів",
};

const STAGES = [
  { value: "application", label: "Підготовка" },
  { value: "enrollment", label: "Зачислення" },
  { value: "relocation", label: "Нострифікація" },
  { value: "legalization", label: "Побут (ВНЖ)" },
  { value: "archive", label: "Архів" },
];

interface DocumentTypeInfoCardProps {
  name: string;
  code: string;
  stage: string;
  description: string;
  deadlineAt: string | null;
  createdAt: string;
  updatedAt: string | null;
  studentName?: string;
  studentId?: number;
  onSave?: (data: { name: string; description: string; stage: string }) => void;
}

export function DocumentTypeInfoCard({
  name,
  code,
  stage,
  description,
  deadlineAt,
  createdAt,
  updatedAt,
  studentName,
  studentId,
  onSave,
}: DocumentTypeInfoCardProps) {
  const navigate = useNavigate();
  const [isOpen, setIsOpen] = useState(true);
  const [isEditing, setIsEditing] = useState(false);
  const [editFormData, setEditFormData] = useState({
    name: "",
    description: "",
    stage: "",
  });

  const stageLabel = STAGE_LABELS[stage] || stage;

  const handleStartEdit = () => {
    setEditFormData({
      name,
      description,
      stage,
    });
    setIsEditing(true);
  };

  const handleCancelEdit = () => {
    setIsEditing(false);
  };

  const handleSave = () => {
    onSave?.(editFormData);
    setIsEditing(false);
  };

  return (
    <Collapsible open={isOpen} onOpenChange={setIsOpen}>
      <Card className="bg-white border border-[#DFE1E6]">
        <CollapsibleTrigger asChild>
          <CardHeader className="border-b border-[#DFE1E6] cursor-pointer hover:bg-[#F4F5F7] transition-colors">
            <div className="flex items-center justify-between">
              <div className="flex items-center gap-2">
                <ChevronRight
                  className={`w-4 h-4 text-[#5E6C84] transition-transform ${isOpen ? "rotate-90" : ""}`}
                />
                <CardTitle className="text-[#172B4D] text-sm uppercase tracking-wide">
                  Інформація про тип документа
                </CardTitle>
              </div>
              {!isEditing && (
                <Button
                  variant="outline"
                  size="sm"
                  onClick={(e: React.MouseEvent) => {
                    e.stopPropagation();
                    handleStartEdit();
                  }}
                  className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7] text-xs"
                >
                  <Edit className="w-4 h-4 mr-2" />
                  Редагувати
                </Button>
              )}
            </div>
          </CardHeader>
        </CollapsibleTrigger>
        <CollapsibleContent>
          <CardContent className="pt-6">
            {!isEditing ? (
              <>
                <div className="grid grid-cols-2 gap-6">
                  <div>
                    <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                      Назва
                    </p>
                    <p className="text-sm text-[#172B4D]">{name}</p>
                  </div>
                  <div>
                    <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                      Код
                    </p>
                    <p className="text-sm text-[#172B4D] font-mono">{code}</p>
                  </div>
                  <div>
                    <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                      Етап
                    </p>
                    <p className="text-sm text-[#172B4D]">{stageLabel}</p>
                  </div>
                  <div>
                    <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                      Дедлайн
                    </p>
                    <p className="text-sm text-[#172B4D]">
                      {deadlineAt
                        ? new Date(deadlineAt).toLocaleDateString("uk-UA")
                        : "Не вказано"}
                    </p>
                  </div>
                  <div>
                    <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                      Створено
                    </p>
                    <p className="text-sm text-[#172B4D]">
                      {new Date(createdAt).toLocaleDateString("uk-UA")}
                    </p>
                  </div>
                  <div>
                    <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                      Оновлено
                    </p>
                    <p className="text-sm text-[#172B4D]">
                      {updatedAt
                        ? new Date(updatedAt).toLocaleDateString("uk-UA")
                        : "Не оновлювалось"}
                    </p>
                  </div>
                  {studentName && studentId && (
                    <div className="col-span-2">
                      <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                        Студент
                      </p>
                      <button
                        onClick={() => navigate(`/students/${studentId}`)}
                        className="text-sm text-[#0052CC] hover:underline"
                      >
                        {studentName}
                      </button>
                    </div>
                  )}
                </div>
                {description && (
                  <div className="pt-6 border-t border-[#DFE1E6] mt-6">
                    <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                      Опис
                    </p>
                    <p className="text-sm text-[#172B4D]">{description}</p>
                  </div>
                )}
              </>
            ) : (
              <>
                <div className="grid grid-cols-2 gap-6">
                  <div>
                    <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                      Назва
                    </Label>
                    <Input
                      value={editFormData.name}
                      onChange={(e) =>
                        setEditFormData({ ...editFormData, name: e.target.value })
                      }
                      className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] focus:bg-white focus:border-[#0052CC]"
                    />
                  </div>
                  <div>
                    <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                      Код
                    </Label>
                    <div className="text-sm text-[#5E6C84] py-2 font-mono">
                      {code} (Фіксовано)
                    </div>
                  </div>
                  <div className="col-span-2">
                    <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                      Етап
                    </Label>
                    <Select
                      value={editFormData.stage}
                      onValueChange={(value: string) =>
                        setEditFormData({ ...editFormData, stage: value })
                      }
                    >
                      <SelectTrigger className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] focus:bg-white focus:border-[#0052CC]">
                        <SelectValue />
                      </SelectTrigger>
                      <SelectContent>
                        {STAGES.map((s) => (
                          <SelectItem key={s.value} value={s.value}>
                            {s.label}
                          </SelectItem>
                        ))}
                      </SelectContent>
                    </Select>
                  </div>
                  <div className="col-span-2">
                    <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                      Опис
                    </Label>
                    <textarea
                      value={editFormData.description}
                      onChange={(e) =>
                        setEditFormData({
                          ...editFormData,
                          description: e.target.value,
                        })
                      }
                      rows={3}
                      className="w-full px-3 py-2 bg-[#FAFBFC] border border-[#DFE1E6] text-sm text-[#172B4D] focus:outline-none focus:bg-white focus:border-[#0052CC] resize-none rounded-md"
                    />
                  </div>
                </div>
                <div className="flex items-center gap-3 mt-6 pt-6 border-t border-[#DFE1E6]">
                  <Button
                    onClick={handleSave}
                    className="bg-[#0052CC] hover:bg-[#0747A6] text-white text-sm"
                  >
                    <Save className="w-4 h-4 mr-2" />
                    Зберегти
                  </Button>
                  <Button
                    variant="outline"
                    onClick={handleCancelEdit}
                    className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7] text-sm"
                  >
                    <X className="w-4 h-4 mr-2" />
                    Скасувати
                  </Button>
                </div>
              </>
            )}
          </CardContent>
        </CollapsibleContent>
      </Card>
    </Collapsible>
  );
}
