import { useRef } from "react";
import { Card, CardContent } from "../../../shared/card";
import { getStudentFullName } from "../../../shared/api/students";

interface StudentTableProps {
    students: Array<{
        id: number;
        firstName: string;
        lastName: string;
        phoneNumber: string;
        user: {
            email: string;
        };
    }>;
    onRowClick: (path: string) => void;
}

export function StudentTable({ students, onRowClick }: StudentTableProps) {
    const tableRef = useRef<HTMLTableElement>(null);
    

    return (
        <Card className="bg-white border border-[#DFE1E6]">
            <CardContent className="p-0">
            <div className="overflow-x-auto">
                <table className="w-full" ref={tableRef}>
                <thead>
                    <tr className="border-b border-[#DFE1E6] bg-[#F4F5F7]">
                    <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">ID</th>
                    <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">Ім'я студента</th>
                    <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">Email</th>
                    <th className="text-left py-3 px-4 text-xs text-[#5E6C84] uppercase tracking-wide">Телефон</th>
                    </tr>
                </thead>
                <tbody>
                    {students.length === 0 ? (
                    <tr>
                        <td colSpan={4} className="py-8 text-center text-[#5E6C84] text-sm">
                        Студентів не знайдено
                        </td>
                    </tr>
                    ) : (
                    students.map(student => {
                        const fullName = getStudentFullName(student);
                        
                        return (
                        <tr 
                            key={student.id} 
                            className="border-b border-[#DFE1E6] hover:bg-[#F4F5F7] transition-colors cursor-pointer"
                            onClick={() => onRowClick(student.id.toString())}
                        >
                            <td className="py-3 px-4">
                            <span className="text-sm text-[#5E6C84]">#{student.id}</span>
                            </td>
                            <td className="py-3 px-4">
                            <div className="text-sm text-[#172B4D]">{fullName}</div>
                            </td>
                            <td className="py-3 px-4">
                            <div className="text-sm text-[#5E6C84]">{student.user.email}</div>
                            </td>
                            <td className="py-3 px-4">
                            <div className="text-sm text-[#5E6C84]">{student.phoneNumber}</div>
                            </td>
                        </tr>
                        );
                    })
                    )}
                </tbody>
                </table>
            </div>
            </CardContent>
        </Card>
    )

}