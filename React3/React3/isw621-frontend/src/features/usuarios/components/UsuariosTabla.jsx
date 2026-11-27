import { MoreHorizontal, Pencil, UserCheck, UserX } from "lucide-react"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import {
    DropdownMenu,
    DropdownMenuContent,
    DropdownMenuItem,
    DropdownMenuSeparator,
    DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu"
import { Skeleton } from "@/components/ui/skeleton"
import {
    Table,
    TableBody,
    TableCell,
    TableHead,
    TableHeader,
    TableRow,
} from "@/components/ui/table"

// Tabla de usuarios (presentación). Avisa al padre con callbacks.
// idUsuarioActual: el usuario con sesión iniciada no puede desactivarse a sí mismo.
export default function UsuariosTabla({ usuarios, loading, idUsuarioActual, onEditar, onCambiarEstado }) {
    return (
        <div className="rounded-lg border bg-background">
            <Table>
                <TableHeader>
                    <TableRow>
                        <TableHead>Usuario</TableHead>
                        <TableHead>Nombre</TableHead>
                        <TableHead className="hidden md:table-cell">Correo</TableHead>
                        <TableHead>Rol</TableHead>
                        <TableHead>Estado</TableHead>
                        <TableHead className="w-12" />
                    </TableRow>
                </TableHeader>
                <TableBody>
                    {loading
                        ? Array.from({ length: 4 }).map((_, i) => (
                            <TableRow key={i}>
                                <TableCell colSpan={6}>
                                    <Skeleton className="h-6 w-full" />
                                </TableCell>
                            </TableRow>
                        ))
                        : usuarios.map((usuario) => {
                            const esActual = String(usuario.idUser) === String(idUsuarioActual)
                            return (
                                <TableRow key={usuario.idUser}>
                                    <TableCell className="font-mono text-xs">{usuario.login}</TableCell>
                                    <TableCell className="font-medium">
                                        {usuario.fullName}
                                        {esActual && <span className="ml-2 text-xs text-muted-foreground">(usted)</span>}
                                    </TableCell>
                                    <TableCell className="hidden md:table-cell">{usuario.email}</TableCell>
                                    <TableCell>
                                        <Badge variant="outline">{usuario.roleName}</Badge>
                                    </TableCell>
                                    <TableCell>
                                        <Badge variant={usuario.status ? "default" : "secondary"}>
                                            {usuario.status ? "Activo" : "Inactivo"}
                                        </Badge>
                                    </TableCell>
                                    <TableCell>
                                        <DropdownMenu>
                                            <DropdownMenuTrigger asChild>
                                                <Button variant="ghost" size="icon-sm" aria-label={`Acciones de ${usuario.login}`}>
                                                    <MoreHorizontal />
                                                </Button>
                                            </DropdownMenuTrigger>
                                            <DropdownMenuContent align="end">
                                                <DropdownMenuItem onSelect={() => onEditar(usuario)}>
                                                    <Pencil />
                                                    Editar
                                                </DropdownMenuItem>
                                                {!esActual && (
                                                    <>
                                                        <DropdownMenuSeparator />
                                                        {usuario.status ? (
                                                            <DropdownMenuItem variant="destructive" onSelect={() => onCambiarEstado(usuario)}>
                                                                <UserX />
                                                                Desactivar
                                                            </DropdownMenuItem>
                                                        ) : (
                                                            <DropdownMenuItem onSelect={() => onCambiarEstado(usuario)}>
                                                                <UserCheck />
                                                                Activar
                                                            </DropdownMenuItem>
                                                        )}
                                                    </>
                                                )}
                                            </DropdownMenuContent>
                                        </DropdownMenu>
                                    </TableCell>
                                </TableRow>
                            )
                        })}
                </TableBody>
            </Table>
        </div>
    )
}
