import { AlertCircle } from "lucide-react";
import { Card, CardContent } from "./card";
import { Button } from "./button";
import { useNavigate } from "react-router-dom";

interface ErrorCardProps {
    error: Error | null;
    refetch: () => void;
}

export function ErrorCard({ error, refetch }: ErrorCardProps){
    const navigate = useNavigate();
    return (
        <div className="flex-1 bg-[#F4F5F7] p-6">
            <Card className="bg-white border border-red-200">
                <CardContent className="pt-6">
                <div className="flex flex-col items-center gap-3 text-center">
                    <AlertCircle className="w-12 h-12 text-red-500" />
                    <h2 className="text-lg font-medium text-[#172B4D]">Помилка завантаження</h2>
                    <p className="text-[#5E6C84] text-sm max-w-md">
                    {error instanceof Error ? error.message : 'Не вдалося завантажити студента. Спробуйте пізніше.'}
                    </p>
                    <div className="flex gap-2 mt-2">
                    <Button
                        onClick={() => navigate('/')}
                        variant="outline"
                        className="bg-white border-[#DFE1E6] text-[#172B4D] hover:bg-[#F4F5F7]"
                    >
                        Назад до списку
                    </Button>
                    <Button
                        onClick={() => refetch()}
                        className="bg-[#0052CC] hover:bg-[#0747A6] text-white"
                    >
                        Спробувати знову
                    </Button>
                    </div>
                </div>
                </CardContent>
            </Card>
        </div>
    );
}