import { ChevronRight, Clock } from "lucide-react";
import { Card, CardContent, CardHeader, CardTitle } from "../../../shared/card";
import {
  Collapsible,
  CollapsibleContent,
  CollapsibleTrigger,
} from "../../../shared/collapsible";
import { useState } from "react";

interface HistoryEntry {
  date: string;
  time: string;
  action: string;
  user: string;
}

interface DocumentHistoryCardProps {
  history?: HistoryEntry[];
}

export function DocumentHistoryCard({ history }: DocumentHistoryCardProps) {
  const [isOpen, setIsOpen] = useState(true);

  // Default history if none provided
  const historyData = history || [
    {
      date: "2024-11-01",
      time: "14:23",
      action: "Тип документа створено",
      user: "Система",
    },
  ];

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
                Історія активності
              </CardTitle>
            </div>
          </CardHeader>
        </CollapsibleTrigger>
        <CollapsibleContent>
          <CardContent className="pt-6">
            <div className="space-y-4">
              {historyData.map((entry, index) => (
                <div
                  key={index}
                  className="flex gap-3 pb-4 border-b border-[#DFE1E6] last:border-0 last:pb-0"
                >
                  <div className="shrink-0">
                    <Clock className="w-4 h-4 text-[#5E6C84] mt-0.5" />
                  </div>
                  <div className="flex-1 text-xs">
                    <p className="text-[#172B4D] mb-1">{entry.action}</p>
                    <p className="text-[#5E6C84]">
                      {entry.date} • {entry.time}
                    </p>
                    <p className="text-[#5E6C84]">{entry.user}</p>
                  </div>
                </div>
              ))}
            </div>
          </CardContent>
        </CollapsibleContent>
      </Card>
    </Collapsible>
  );
}
