import { ChevronLeft, ChevronRight, Plus } from "lucide-react";
import { Card, CardContent, CardHeader, CardTitle } from "../../../shared/card";
import { Collapsible, CollapsibleContent, CollapsibleTrigger } from "../../../shared/collapsible";
import { Button } from "../../../shared/button";
import { StatusBadge } from "../../../shared/status-badge";
import { useNavigate } from "react-router-dom";
import { useState } from "react";
import { documents, getDaysUntil } from "../../../shared/api/mockData";

export function DocumentsCard(){
    const [isDocsOpen, setIsDocsOpen] = useState(true);
    const [showAddDocumentModal, setShowAddDocumentModal] = useState(false);

    const [docsCurrentPage, setDocsCurrentPage] = useState(1);
    const docsItemsPerPage = 5;
    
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
                                onClick={() => setShowAddDocumentModal(true)}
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
                                    Дата закінчення
                                </th>
                                <th className="text-center py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">
                                    Залишилось нів
                                </th>
                                </tr>
                            </thead>
                            <tbody>
                                {currentDocs.map((doc) => {
                                    const daysLeft = getDaysUntil(doc.expiryDate);
                                    return (
                                    <tr
                                        key={doc.id}
                                        className="border-b border-[#DFE1E6] hover:bg-[#F4F5F7] cursor-pointer transition-colors"
                                        onClick={() => navigate(`/documents/${doc.id}`)}
                                    >
                                        <td className="py-3 px-4 text-sm text-[#0052CC] hover:underline">
                                        {doc.type}
                                        </td>
                                        <td className="py-3 px-4">
                                        <StatusBadge status={doc.status} size="sm" />
                                        </td>
                                        <td className="py-3 px-4 text-sm text-[#5E6C84]">
                                        {doc.expiryDate}
                                        </td>
                                        <td className="py-3 px-4 text-center">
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
                                        </td>
                                    </tr>
                                    );
                                })}
                            </tbody>
                            </table>
                        </div>
                        {totalDocsPages > 1 && (
                            <div className="flex justify-center mt-4">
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
                                disabled={docsCurrentPage * docsItemsPerPage >= documents.length}
                                className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7] text-xs"
                            >
                                Наступна
                                <ChevronRight className="w-4 h-4 ml-2" />
                            </Button>
                            </div>
                        )}
                        </CardContent>
                    </CollapsibleContent>
                </Card>
            </Collapsible>
        </div>
        
    )
}