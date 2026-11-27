import { useState } from "react"
import { Search, X } from "lucide-react"
import { Badge } from "@/components/ui/badge"
import { Checkbox } from "@/components/ui/checkbox"
import { Input } from "@/components/ui/input"
import { cn } from "@/lib/utils"

// Selector de proveedores para listas largas (componente de PRESENTACIÓN).
//   - value: arreglo de ids seleccionados      - onChange: devuelve el arreglo nuevo
// Tiene buscador, lista con altura fija (scroll) y chips de los seleccionados.
// El texto de búsqueda es estado LOCAL: no forma parte del formulario.
export default function ProveedoresSelector({ proveedores, value, onChange, invalid }) {
    const [busqueda, setBusqueda] = useState("")

    const texto = busqueda.trim().toLowerCase()
    const visibles = texto
        ? proveedores.filter((p) => p.supplierName.toLowerCase().includes(texto))
        : proveedores
    const seleccionados = proveedores.filter((p) => value.includes(p.idSupplier))

    const alternar = (id, marcado) =>
        onChange(marcado ? [...value, id] : value.filter((x) => x !== id))

    return (
        <div className="grid gap-2">
            {/* Chips: se ven los elegidos aunque la lista esté filtrada o con scroll */}
            {seleccionados.length > 0 && (
                <div className="flex flex-wrap gap-1.5 text-foreground">
                    {seleccionados.map((p) => (
                        <Badge key={p.idSupplier} variant="secondary" className="gap-1 pr-1">
                            {p.supplierName}
                            <button
                                type="button"
                                onClick={() => alternar(p.idSupplier, false)}
                                className="rounded-sm opacity-60 hover:opacity-100"
                                aria-label={`Quitar ${p.supplierName}`}
                            >
                                <X className="size-3" />
                            </button>
                        </Badge>
                    ))}
                </div>
            )}

            <div className={cn("rounded-md border", invalid && "border-destructive")}>
                <div className="relative border-b">
                    <Search className="pointer-events-none absolute top-1/2 left-2.5 size-4 -translate-y-1/2 text-muted-foreground" />
                    <Input
                        value={busqueda}
                        onChange={(event) => setBusqueda(event.target.value)}
                        // Enter dentro del buscador no debe enviar el formulario
                        onKeyDown={(event) => event.key === "Enter" && event.preventDefault()}
                        placeholder="Buscar proveedor..."
                        aria-label="Buscar proveedor"
                        className="border-0 pl-8 shadow-none focus-visible:ring-0"
                    />
                </div>

                {/* relative: el Checkbox de Radix tiene un input oculto con position absolute;
                    sin relative ese input escapa del scroll y alarga el diálogo */}
                <div className="relative max-h-48 overflow-y-auto p-1">
                    {visibles.length === 0 ? (
                        <p className="px-2 py-3 text-sm text-muted-foreground">
                            Ningún proveedor coincide con «{busqueda}».
                        </p>
                    ) : (
                        visibles.map((p) => (
                            <label
                                key={p.idSupplier}
                                className="flex cursor-pointer items-center gap-2 rounded-sm px-2 py-1.5 text-sm text-foreground hover:bg-accent"
                            >
                                <Checkbox
                                    checked={value.includes(p.idSupplier)}
                                    onCheckedChange={(checked) => alternar(p.idSupplier, checked === true)}
                                />
                                <span className="flex-1 truncate">{p.supplierName}</span>
                                {p.legalEntityNumber && (
                                    <span className="text-xs text-muted-foreground">{p.legalEntityNumber}</span>
                                )}
                            </label>
                        ))
                    )}
                </div>

                <div className="flex items-center justify-between border-t px-3 py-1.5 text-xs text-muted-foreground">
                    <span>
                        {value.length} de {proveedores.length} seleccionados
                    </span>
                    {value.length > 0 && (
                        <button type="button" onClick={() => onChange([])} className="hover:text-foreground">
                            Limpiar selección
                        </button>
                    )}
                </div>
            </div>
        </div>
    )
}
