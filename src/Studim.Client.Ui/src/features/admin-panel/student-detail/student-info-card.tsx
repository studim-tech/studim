import { ChevronRight, Edit, Save, X, Loader2 } from "lucide-react";
import { Card, CardContent, CardHeader, CardTitle } from "../../../shared/card";
import { Collapsible, CollapsibleContent, CollapsibleTrigger } from "../../../shared/collapsible";
import { Button } from "../../../shared/button";
import { Label } from "../../../shared/label";
import { Input } from "../../../shared/input";
import { useState } from "react";
import { useUpdateStudent } from "../../../shared/api/students";

interface StudentInfoCardProps {
    studentId: number;
    firstName: string;
    lastName: string;
    email: string;
    phoneNumber: string;
}

export function StudentInfoCard({ studentId, firstName, lastName, email, phoneNumber }: StudentInfoCardProps) {
    const [isEditingInfo, setIsEditingInfo] = useState(false);
    const [editFormData, setEditFormData] = useState({
        firstName: "",
        lastName: "",
    });
    const [isInfoOpen, setIsInfoOpen] = useState(true);

    const updateStudentMutation = useUpdateStudent();

    const handleStartEditInfo = () => {
        setEditFormData({
            firstName: firstName,
            lastName: lastName,
        });
        setIsEditingInfo(true);
    };

    const handleCancelEditInfo = () => {
        setIsEditingInfo(false);
    };

    const handleSaveEditInfo = () => {
        updateStudentMutation.mutate(
            {
                id: studentId,
                data: {
                    firstName: editFormData.firstName,
                    lastName: editFormData.lastName,
                },
            },
            {
                onSuccess: () => {
                    setIsEditingInfo(false);
                },
            }
        );
    };

    return (
        <Collapsible open={isInfoOpen} onOpenChange={setIsInfoOpen}>
            <Card className="bg-white border border-[#DFE1E6]">
                <CollapsibleTrigger asChild>
                <CardHeader className="border-b border-[#DFE1E6] cursor-pointer hover:bg-[#F4F5F7] transition-colors">
                    <div className="flex items-center justify-between">
                    <div className="flex items-center gap-2">
                        <ChevronRight className={`w-4 h-4 text-[#5E6C84] transition-transform ${isInfoOpen ? 'rotate-90' : ''}`} />
                        <CardTitle className="text-[#172B4D] text-sm uppercase tracking-wide">
                        Інформація про студента
                        </CardTitle>
                    </div>
                    {!isEditingInfo && (
                        <Button
                        variant="outline"
                        size="sm"
                        onClick={(e: React.MouseEvent) => {
                            e.stopPropagation();
                            handleStartEditInfo();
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
                    {!isEditingInfo ? (
                    <>
                        <div className="grid grid-cols-2 gap-6">
                        <div>
                            <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                            Ім'я
                            </p>
                            <p className="text-sm text-[#172B4D]">{firstName || '—'}</p>
                        </div>
                        <div>
                            <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                            Прізвище
                            </p>
                            <p className="text-sm text-[#172B4D]">{lastName || '—'}</p>
                        </div>
                        <div className="col-span-2">
                            <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                                Електронна пошта
                            </p>
                            <p className="text-sm text-[#172B4D]">{email}</p>
                        </div>
                        <div className="col-span-2">
                            <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                                Номер телефону
                            </p>
                            <p className="text-sm text-[#172B4D]">{phoneNumber || '—'}</p>
                        </div>
                        </div>
                    </>
                    ) : (
                    <>
                        <div className="grid grid-cols-2 gap-6">
                        <div>
                            <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                                Ім'я
                            </Label>
                            <Input
                                value={editFormData.firstName}
                                onChange={(e) => setEditFormData({ ...editFormData, firstName: e.target.value })}
                                className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] focus:bg-white focus:border-[#0052CC]"
                                disabled={updateStudentMutation.isPending}
                            />
                        </div>
                        <div>
                            <Label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">
                            Прізвище
                            </Label>
                            <Input
                                value={editFormData.lastName}
                                onChange={(e) => setEditFormData({ ...editFormData, lastName: e.target.value })}
                                className="bg-[#FAFBFC] border-[#DFE1E6] text-[#172B4D] focus:bg-white focus:border-[#0052CC]"
                                disabled={updateStudentMutation.isPending}
                            />
                        </div>
                        <div className="col-span-2">
                            <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                            Електронна пошта
                            </p>
                            <p className="text-sm text-[#172B4D]">{email}</p>
                        </div>

                        <div className="col-span-2">
                            <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-2">
                            Номер телефону
                            </p>
                            <p className="text-sm text-[#172B4D]">{phoneNumber || '—'}</p>
                        </div>
                        
                        </div>
                        {updateStudentMutation.isError && (
                            <div className="mt-4 p-3 bg-[#FFEBE6] border border-[#FF8F73] rounded text-sm text-[#DE350B]">
                                Помилка при збереженні: {updateStudentMutation.error?.message || 'Невідома помилка'}
                            </div>
                        )}
                        <div className="flex justify-end gap-2 mt-6 pt-6 border-t border-[#DFE1E6]">
                        <Button
                            variant="outline"
                            size="sm"
                            onClick={handleCancelEditInfo}
                            className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7]"
                            disabled={updateStudentMutation.isPending}
                        >
                            <X className="w-4 h-4 mr-2" />
                            Скасувати
                        </Button>
                        <Button
                            size="sm"
                            onClick={handleSaveEditInfo}
                            className="bg-[#0052CC] hover:bg-[#0747A6] text-white"
                            disabled={updateStudentMutation.isPending}
                        >
                            {updateStudentMutation.isPending ? (
                                <Loader2 className="w-4 h-4 mr-2 animate-spin" />
                            ) : (
                                <Save className="w-4 h-4 mr-2" />
                            )}
                            {updateStudentMutation.isPending ? 'Збереження...' : 'Зберегти'}
                        </Button>
                        </div>
                    </>
                    )}
                </CardContent>
                </CollapsibleContent>
            </Card>
        </Collapsible>
    )
}