import { Card, CardContent } from "../../../shared/card";


interface SearchBarProps {
    searchQuery: string;
    setSearchQuery: (query: string) => void;
}

export function SearchBar({ searchQuery, setSearchQuery }: SearchBarProps) {
    return (
        <Card className="mb-4 bg-white border border-[#DFE1E6]">
            <CardContent className="pt-5 pb-5">
            <div>
                <label className="text-xs text-[#5E6C84] mb-2 block uppercase tracking-wide">Пошук</label>
                <input
                    type="text"
                    placeholder="Пошук за ім'ям, email..."
                    value={searchQuery}
                    onChange={(e) => setSearchQuery(e.target.value)}
                    className="w-full px-3 py-1.5 bg-[#FAFBFC] border border-[#DFE1E6] rounded-md text-sm text-[#172B4D] placeholder-[#5E6C84] focus:outline-none focus:bg-white focus:border-[#0052CC] transition-colors"
                />
            </div>
            </CardContent>
        </Card>
    )
}
