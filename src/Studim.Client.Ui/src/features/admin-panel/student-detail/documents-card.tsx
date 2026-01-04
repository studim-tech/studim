import { ChevronLeft, ChevronRight, Plus, Loader2 } from "lucide-react";
import { Card, CardContent, CardHeader, CardTitle } from "../../../shared/card";
import { Collapsible, CollapsibleContent, CollapsibleTrigger } from "../../../shared/collapsible";
import { Button } from "../../../shared/button";
import { useNavigate } from "react-router-dom";
import { useState } from "react";
import { useStudentDocuments } from "../../../shared/api/students";
import {
    StudentDocumentState,
    getDocumentStateLabel,
} from "../../../shared/api/students/types";

interface DocumentsCardProps {
    studentId: number;
    onAddClick: () => void;
}

function getStateStyles(state: StudentDocumentState): string {
    switch (state) {
        case StudentDocumentState.NotUploaded:
            return "bg-[#F4F5F7] text-[#5E6C84] border-[#DFE1E6]";
        case StudentDocumentState.Uploaded:
            return "bg-[#DEEBFF] text-[#0052CC] border-[#4C9AFF]";
        case StudentDocumentState.InReview:
            return "bg-[#FFF7D6] text-[#FF991F] border-[#FFAB00]";
        case StudentDocumentState.Approved:
            return "bg-[#E3FCEF] text-[#006644] border-[#57D9A3]";
        case StudentDocumentState.Rejected:
            return "bg-[#FFEBE6] text-[#DE350B] border-[#FF8F73]";
        default:
            return "bg-[#F4F5F7] text-[#5E6C84] border-[#DFE1E6]";
    }
}

function getDaysUntilDeadline(deadlineAt: string | null): number | null {
    if (!deadlineAt) return null;
    const deadline = new Date(deadlineAt);
    const today = new Date();
    today.setHours(0, 0, 0, 0);
    deadline.setHours(0, 0, 0, 0);
    const diffTime = deadline.getTime() - today.getTime();
    return Math.ceil(diffTime / (1000 * 60 * 60 * 24));
}

export function DocumentsCard({ studentId, onAddClick }: DocumentsCardProps) {
    const [isDocsOpen, setIsDocsOpen] = useState(true);
    const [docsCurrentPage, setDocsCurrentPage] = useState(1);
    const docsItemsPerPage = 5;

    const { data, isLoading, isError } = useStudentDocuments(studentId);

    const documents = data?.documents ?? [];
    const totalDocsPages = Math.ceil(documents.length / docsItemsPerPage);
    const currentDocs = documents.slice(
        (docsCurrentPage - 1) * docsItemsPerPage,
        docsCurrentPage * docsItemsPerPage
    );

    const navigate = useNavigate();

    return (
        <div>
            <Collapsible open={isDocsOpen} onOpenChange={setIsDocsOpen}>
                <Card className="bg-white border border-[#DFE1E6]">
                    <CollapsibleTrigger asChild>
                        <CardHeader className="border-b border-[#DFE1E6] cursor-pointer hover:bg-[#F4F5F7] transition-colors">
                            <div className="flex items-center justify-between">
                                <div className="flex items-center gap-2">
                                    <ChevronRight className={`w-4 h-4 text-[#5E6C84] transition-transform ${isDocsOpen ? 'rotate-90' : ''}`} />
                                    <CardTitle className="text-[#172B4D] text-sm uppercase tracking-wide">
                                        Документи
                                    </CardTitle>
                                </div>
                                <Button
                                    variant="outline"
                                    size="sm"
                                    onClick={(e: React.MouseEvent) => { e.stopPropagation(); onAddClick?.(); }}
                                    className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7] text-xs"
                                >
                                    <Plus className="w-4 h-4 mr-2" />
                                    Додати документ
                                </Button>
                            </div>
                        </CardHeader>
                    </CollapsibleTrigger>
                    <CollapsibleContent>
                        <CardContent className="p-0">
                            {isLoading ? (
                                <div className="flex items-center justify-center py-8">
                                    <Loader2 className="w-6 h-6 animate-spin text-[#0052CC]" />
                                    <span className="ml-2 text-sm text-[#5E6C84]">Завантаження документів...</span>
                                </div>
                            ) : isError ? (
                                <div className="py-8 text-center text-sm text-[#DE350B]">
                                    Помилка завантаження документів
                                </div>
                            ) : documents.length === 0 ? (
                                <div className="py-8 text-center text-sm text-[#5E6C84]">
                                    Документи не знайдено
                                </div>
                            ) : (
                                <>
                                    <div className="overflow-x-auto">
                                        <table className="w-full">
                                            <thead>
                                                <tr className="border-b border-[#DFE1E6] bg-[#F4F5F7]">
                                                    <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">
                                                        Тип документа
                                                    </th>
                                                    <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">
                                                        Статус
                                                    </th>
                                                    <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">
                                                        Дедлайн
                                                    </th>
                                                    <th className="text-center py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">
                                                        Залишилось днів
                                                    </th>
                                                </tr>
                                            </thead>
                                            <tbody>
                                                {currentDocs.map((doc) => {
                                                    const daysLeft = getDaysUntilDeadline(doc.deadlineAt);
                                                    return (
                                                        <tr
                                                            key={doc.id}
                                                            className="border-b border-[#DFE1E6] hover:bg-[#F4F5F7] cursor-pointer transition-colors"
                                                            onClick={() => navigate(`/documents/${doc.id}`)}
                                                        >
                                                            <td className="py-3 px-4">
                                                                <div className="flex flex-col">
                                                                    <span className="text-sm text-[#0052CC] hover:underline">
                                                                        {doc.documentTypeName}
                                                                    </span>
                                                                    {doc.isMandatory && (
                                                                        <span className="text-xs text-[#DE350B]">Обов'язковий</span>
                                                                    )}
                                                                </div>
                                                            </td>
                                                            <td className="py-3 px-4">
                                                                <span className={`inline-flex items-center px-2 py-1 text-xs uppercase tracking-wide border rounded-md ${getStateStyles(doc.state)}`}>
                                                                    {getDocumentStateLabel(doc.state)}
                                                                </span>
                                                            </td>
                                                            <td className="py-3 px-4 text-sm text-[#5E6C84]">
                                                                {doc.deadlineAt
                                                                    ? new Date(doc.deadlineAt).toLocaleDateString("uk-UA")
                                                                    : "—"}
                                                            </td>
                                                            <td className="py-3 px-4 text-center">
                                                                {daysLeft !== null ? (
                                                                    <span
                                                                        className={`inline-flex items-center px-2 py-1 text-xs uppercase tracking-wide border rounded-md ${
                                                                            daysLeft < 0
                                                                                ? "bg-[#FFEBE6] text-[#DE350B] border-[#FF8F73]"
                                                                                : daysLeft <= 3
                                                                                ? "bg-[#FFF7D6] text-[#FF991F] border-[#FFAB00]"
                                                                                : "bg-[#E3FCEF] text-[#006644] border-[#57D9A3]"
                                                                        }`}
                                                                    >
                                                                        {daysLeft < 0 ? "Прострочено" : `${daysLeft} днів`}
                                                                    </span>
                                                                ) : (
                                                                    <span className="text-sm text-[#5E6C84]">—</span>
                                                                )}
                                                            </td>
                                                        </tr>
                                                    );
                                                })}
                                            </tbody>
                                        </table>
                                    </div>
                                    {totalDocsPages > 1 && (
                                        <div className="flex justify-center gap-2 py-4">
                                            <Button
                                                variant="outline"
                                                size="sm"
                                                onClick={() => setDocsCurrentPage(docsCurrentPage - 1)}
                                                disabled={docsCurrentPage === 1}
                                                className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7] text-xs"
                                            >
                                                <ChevronLeft className="w-4 h-4 mr-2" />
                                                Попередня
                                            </Button>
                                            <Button
                                                variant="outline"
                                                size="sm"
                                                onClick={() => setDocsCurrentPage(docsCurrentPage + 1)}
                                                disabled={docsCurrentPage >= totalDocsPages}
                                                className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7] text-xs"
                                            >
                                                Наступна
                                                <ChevronRight className="w-4 h-4 ml-2" />
                                            </Button>
                                        </div>
                                    )}
                                </>
                            )}
                        </CardContent>
                    </CollapsibleContent>
                </Card>
            </Collapsible>
        </div>
    );
}