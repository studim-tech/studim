import { ChevronRight, Plus } from "lucide-react";
import { Card, CardContent, CardHeader, CardTitle } from "../../../shared/card";
import { Collapsible, CollapsibleContent, CollapsibleTrigger } from "../../../shared/collapsible";
import { Button } from "../../../shared/button";
import { useState } from "react";
import { getAddressesByStudentId } from "../../../shared/api/mockData";
import { useParams } from "react-router-dom";

export function AddressCard(){
    const [isAddressesOpen, setIsAddressesOpen] = useState(true);
    const [showAddAddressModal, setShowAddAddressModal] = useState(false);
    const { studentId } = useParams<{ studentId: string }>();


    const addresses = getAddressesByStudentId(studentId || "");
    return (
        <Collapsible open={isAddressesOpen} onOpenChange={setIsAddressesOpen}>
            <Card className="bg-white border border-[#DFE1E6]">
                <CollapsibleTrigger asChild>
                    <CardHeader className="border-b border-[#DFE1E6] cursor-pointer hover:bg-[#F4F5F7] transition-colors">
                    <div className="flex items-center justify-between">
                        <div className="flex items-center gap-2">
                        <ChevronRight className={`w-4 h-4 text-[#5E6C84] transition-transform ${isAddressesOpen ? 'rotate-90' : ''}`} />
                        <CardTitle className="text-[#172B4D] text-sm uppercase tracking-wide">
                            Адреси
                        </CardTitle>
                        </div>
                        <Button
                            variant="outline"
                            size="sm"
                            onClick={() => setShowAddAddressModal(true)}
                            className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7] text-xs"
                        >
                        <Plus className="w-4 h-4 mr-2" />
                        Додати
                        </Button>
                    </div>
                    </CardHeader>
                </CollapsibleTrigger>
                <CollapsibleContent>
                    <CardContent className="pt-6">
                    {addresses.length > 0 ? (
                        <div className="space-y-4">
                        {addresses.map((addr) => (
                            <div
                            key={addr.id}
                            className="p-3 border border-[#DFE1E6] bg-[#F4F5F7]"
                            >
                            <div className="flex items-center justify-between mb-2">
                                <span className="inline-flex items-center px-2 py-1 text-xs uppercase tracking-wide border bg-white text-[#0052CC] border-[#0052CC]">
                                {addr.type}
                                </span>
                                {addr.dormName && (
                                <span className="text-xs text-[#5E6C84]">
                                    {addr.dormName}
                                </span>
                                )}
                            </div>
                            <div className="space-y-2">
                                <div>
                                <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1">
                                    Адреса
                                </p>
                                <p className="text-sm text-[#172B4D]">{addr.street}</p>
                                </div>
                                <div className="grid grid-cols-2 gap-2">
                                <div>
                                    <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1">
                                    Місто
                                    </p>
                                    <p className="text-sm text-[#172B4D]">{addr.city}</p>
                                </div>
                                <div>
                                    <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1">
                                    Поштовий індекс
                                    </p>
                                    <p className="text-sm text-[#172B4D]">{addr.postalCode}</p>
                                </div>
                                </div>
                                <div>
                                <p className="text-xs text-[#5E6C84] uppercase tracking-wide mb-1">
                                    Країна
                                </p>
                                <p className="text-sm text-[#172B4D]">{addr.country}</p>
                                </div>
                                {addr.validFrom && (
                                <div className="text-xs text-[#5E6C84] pt-2 border-t border-[#DFE1E6]">
                                    Дійсно: {addr.validFrom}
                                    {addr.validTo && ` - ${addr.validTo}`}
                                </div>
                                )}
                            </div>
                            </div>
                        ))}
                        </div>
                    ) : (
                        <p className="text-sm text-[#5E6C84] text-center py-4">
                        Адреси не додано
                        </p>
                    )}
                    </CardContent>
                </CollapsibleContent>
            </Card>
        </Collapsible>
    )
}