import { Link, useLocation } from "react-router"
import { Eye, ImageOff, MoreHorizontal, Pencil, Trash2 } from "lucide-react"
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
import { formatCurrency, resolveImageUrl } from "@/utils/format"

// Componente de presentación: recibe datos por props y los dibuja.
// No sabe de dónde vienen los productos ni hace peticiones.
// Los nombres de las propiedades son los del DTO de la API (ProductListDto).
// Comunicación hacia arriba: cuando el usuario elige Editar o Desactivar,
// la tabla solo AVISA al padre con onEditar / onEliminar (callbacks).
// soloLectura oculta las acciones (productos inactivos).
export default function ProductosTabla({
    productos,
    loading,
    filas = 5,
    soloLectura = false,
    onEditar,
    onEliminar,
}) {
    const location = useLocation()

    return (
        <div className="rounded-lg border bg-background">
            <Table>
                <TableHeader>
                    <TableRow>
                        <TableHead className="w-14" />
                        <TableHead>Producto</TableHead>
                        <TableHead className="hidden md:table-cell">Categoría</TableHead>
                        <TableHead className="hidden lg:table-cell">Bodega</TableHead>
                        <TableHead className="text-right">Precio</TableHead>
                        <TableHead className="hidden text-right sm:table-cell">Stock</TableHead>
                        <TableHead className="hidden text-right lg:table-cell">Valor inventario</TableHead>
                        <TableHead className="w-12" />
                    </TableRow>
                </TableHeader>
                <TableBody>
                    {loading
                        ? Array.from({ length: filas }).map((_, i) => (
                            <TableRow key={i}>
                                <TableCell colSpan={8}>
                                    <Skeleton className="h-8 w-full" />
                                </TableCell>
                            </TableRow>
                        ))
                        : productos.map((producto) => (
                            <TableRow key={producto.idProduct}>
                                <TableCell>
                                    {producto.imageUrl ? (
                                        <img
                                            src={resolveImageUrl(producto.imageUrl)}
                                            alt={producto.productName}
                                            className="size-10 rounded-md border object-cover"
                                        />
                                    ) : (
                                        <div className="flex size-10 items-center justify-center rounded-md border bg-muted">
                                            <ImageOff className="size-4 text-muted-foreground" />
                                        </div>
                                    )}
                                </TableCell>
                                <TableCell className="font-medium">{producto.productName}</TableCell>
                                <TableCell className="hidden md:table-cell">{producto.categoryName}</TableCell>
                                <TableCell className="hidden lg:table-cell">{producto.warehouseName}</TableCell>
                                <TableCell className="text-right">{formatCurrency(producto.price)}</TableCell>
                                <TableCell className="hidden text-right sm:table-cell">
                                    {producto.stockQuantity}
                                </TableCell>
                                <TableCell className="hidden text-right lg:table-cell">
                                    {formatCurrency(producto.inventoryValue)}
                                </TableCell>
                                <TableCell>
                                    {soloLectura ? null : (
                                        <DropdownMenu>
                                            <DropdownMenuTrigger asChild>
                                                <Button
                                                    variant="ghost"
                                                    size="icon-sm"
                                                    aria-label={`Acciones de ${producto.productName}`}
                                                >
                                                    <MoreHorizontal />
                                                </Button>
                                            </DropdownMenuTrigger>
                                            <DropdownMenuContent align="end">
                                                <DropdownMenuItem asChild>
                                                    {/* state: se envían los filtros actuales para poder regresar a ellos */}
                                                    <Link to={`/productos/${producto.idProduct}`} state={{ from: location.search }}>
                                                        <Eye />
                                                        Ver detalle
                                                    </Link>
                                                </DropdownMenuItem>
                                                {onEditar && (<DropdownMenuItem onSelect={() => onEditar(producto)}>
                                                    <Pencil />
                                                    Editar
                                                </DropdownMenuItem>
                                                )}
                                                <DropdownMenuSeparator />
                                                {onEliminar && (
                                                    <DropdownMenuItem variant="destructive" onSelect={() => onEliminar(producto)}>
                                                        <Trash2 />
                                                        Desactivar
                                                    </DropdownMenuItem>
                                                )}
                                            </DropdownMenuContent>
                                        </DropdownMenu>
                                    )}
                                </TableCell>
                            </TableRow>
                        ))}
                </TableBody>
            </Table>
        </div>
    )
}
