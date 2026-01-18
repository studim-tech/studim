import { ChevronRight } from "lucide-react";
import { useNavigate } from "react-router-dom";
import { Card, CardContent, CardHeader, CardTitle } from "../../../shared/card";
import {
  Collapsible,
  CollapsibleContent,
  CollapsibleTrigger,
} from "../../../shared/collapsible";
import { useState } from "react";

// Stage labels mapping
const STAGE_LABELS: Record<string, string> = {
  application: "Підготовка",
  enrollment: "Зачислення",
  relocation: "Нострифікація",
  legalization: "Побут (ВНЖ)",
  archive: "Архів",
};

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
}: DocumentTypeInfoCardProps) {
  const navigate = useNavigate();
  const [isOpen, setIsOpen] = useState(true);

  const stageLabel = STAGE_LABELS[stage] || stage;

  return (
    <Collapsible open={isOpen} onOpenChange={setIsOpen}>
      <Card className="bg-white border border-[#DFE1E6]">
        <CollapsibleTrigger asChild>
          <CardHeader className="border-b border-[#DFE1E6] cursor-pointer hover:bg-[#F4F5F7] transition-colors">
            <div className="flex items-center gap-2">
              <ChevronRight
                className={`w-4 h-4 text-[#5E6C84] transition-transform ${isOpen ? "rotate-90" : ""}`}
              />
              <CardTitle className="text-[#172B4D] text-sm uppercase tracking-wide">
                Інформація про тип документа
              </CardTitle>
            </div>
          </CardHeader>
        </CollapsibleTrigger>
        <CollapsibleContent>
          <CardContent className="pt-6">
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
          </CardContent>
        </CollapsibleContent>
      </Card>
    </Collapsible>
  );
}
