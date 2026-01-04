import { ChevronRight, Clock } from "lucide-react";
import { Card, CardContent, CardHeader, CardTitle } from "../../../shared/card";
import { Collapsible, CollapsibleContent, CollapsibleTrigger } from "../../../shared/collapsible";
import { useState } from "react";

export function ActivityHistoryCard(){
    const [history] = useState([
        {
            date: "2024-09-15",
            time: "10:30",
            action: "Профіль студента створено",
            user: "Anna Petrenko",
            oldStatus: null,
            newStatus: "Application" as const,
        },
        {
            date: "2024-10-01",
            time: "14:20",
            action: "Етап змінено",
            user: "Viktor Kovalchuk",
            oldStatus: "Application" as const,
            newStatus: "Contract & Payment" as const,
        },
        {
            date: "2024-10-15",
            time: "09:15",
            action: "Документ завантажено",
            user: "Система",
            oldStatus: null,
            newStatus: null,
        },
    ]);
    const [isHistoryOpen, setIsHistoryOpen] = useState(true);

    return (
         <Collapsible open={isHistoryOpen} onOpenChange={setIsHistoryOpen}>
            <Card className="bg-white border border-[#DFE1E6]">
                <CollapsibleTrigger asChild>
                    <CardHeader className="border-b border-[#DFE1E6] cursor-pointer hover:bg-[#F4F5F7] transition-colors">
                    <div className="flex items-center justify-between">
                        <div className="flex items-center gap-2">
                        <ChevronRight className={`w-4 h-4 text-[#5E6C84] transition-transform ${isHistoryOpen ? 'rotate-90' : ''}`} />
                        <CardTitle className="text-[#172B4D] text-sm uppercase tracking-wide">
                            Історія активності
                        </CardTitle>
                        </div>
                    </div>
                    </CardHeader>
                </CollapsibleTrigger>
            <CollapsibleContent>
                <CardContent className="pt-6">
                    <div className="space-y-4">
                        {history.map((entry, index) => (
                        <div
                            key={index}
                            className="flex gap-3 pb-4 border-b border-[#DFE1E6] last:border-0 last:pb-0"
                        >
                            <div className="shrink-0">
                                <Clock className="w-4 h-4 text-[#5E6C84] mt-0.5" />
                            </div>
                            <div className="flex-1 text-xs">
                            <p className="text-[#172B4D] mb-1">
                                {entry.action}
                                {entry.oldStatus && entry.newStatus && (
                                <>
                                    {" from "}
                                    <span className="text-[#5E6C84]">
                                    {entry.oldStatus}
                                    </span>
                                    {" to "}
                                    <span className="text-[#0052CC]">
                                    {entry.newStatus}
                                    </span>
                                </>
                                )}
                            </p>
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
    )
}