import { Link } from "react-router"
import { ShieldX } from "lucide-react"
import { Button } from "@/components/ui/button"

// Se muestra cuando RoleRoute rechaza una ruta o cuando la API responde 403.
export default function SinPermisosPage() {
    return (
        <div className="flex flex-col items-center gap-4 py-16 text-center">
            <ShieldX className="size-12 text-destructive" />
            <div className="grid gap-1">
                <h1 className="text-2xl font-semibold">Sin permisos</h1>
                <p className="text-muted-foreground">
                    Su rol no tiene acceso a esta pantalla u operación.
                </p>
            </div>
            <Button asChild variant="outline">
                <Link to="/">Volver al inicio</Link>
            </Button>
        </div>
    )
}
