import { Search, X } from "lucide-react"
import { Button } from "@/components/ui/button"
import { Input } from "@/components/ui/input"
import {
    Select,
    SelectContent,
    SelectItem,
    SelectTrigger,
    SelectValue,
} from "@/components/ui/select"

// Búsqueda y filtros del listado de usuarios (presentación).
// Mismo patrón que ProductosFiltros: solo avisa los cambios con onChange.
export default function UsuariosFiltros({ filtros, roles, onChange, onClear }) {
    function handleSubmit(event) {
        event.preventDefault()
        const formData = new FormData(event.currentTarget)
        onChange({ search: formData.get("search").trim() })
    }

    return (
        <div className="flex flex-col gap-3 md:flex-row md:items-center">
            <form key={filtros.search} onSubmit={handleSubmit} className="flex flex-1 gap-2">
                <Input
                    name="search"
                    placeholder="Buscar por usuario, nombre o correo..."
                    defaultValue={filtros.search}
                />
                <Button type="submit" variant="secondary">
                    <Search />
                    Buscar
                </Button>
            </form>

            <Select
                value={filtros.role || "todos"}
                onValueChange={(valor) => onChange({ role: valor === "todos" ? "" : valor })}
            >
                <SelectTrigger className="md:w-44">
                    <SelectValue placeholder="Rol" />
                </SelectTrigger>
                <SelectContent>
                    <SelectItem value="todos">Todos los roles</SelectItem>
                    {roles.map((rol) => (
                        <SelectItem key={rol.idRole} value={rol.roleName}>
                            {rol.roleName}
                        </SelectItem>
                    ))}
                </SelectContent>
            </Select>

            <Select
                value={filtros.status || "todos"}
                onValueChange={(valor) => onChange({ status: valor === "todos" ? "" : valor })}
            >
                <SelectTrigger className="md:w-40">
                    <SelectValue placeholder="Estado" />
                </SelectTrigger>
                <SelectContent>
                    <SelectItem value="todos">Todos</SelectItem>
                    <SelectItem value="true">Activos</SelectItem>
                    <SelectItem value="false">Inactivos</SelectItem>
                </SelectContent>
            </Select>

            <Button variant="ghost" onClick={onClear}>
                <X />
                Limpiar
            </Button>
        </div>
    )
}
