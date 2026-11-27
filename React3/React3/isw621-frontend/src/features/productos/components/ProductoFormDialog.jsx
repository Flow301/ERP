import { toast } from "sonner"
import {
    Dialog,
    DialogContent,
    DialogDescription,
    DialogHeader,
    DialogTitle,
} from "@/components/ui/dialog"
import { Skeleton } from "@/components/ui/skeleton"
import EstadoError from "@/components/shared/EstadoError"
import { useCatalogos } from "@/hooks/useCatalogos"
import { useProducto } from "@/hooks/useProducto"
import {
    CAMPOS_PRODUCTO,
    productoVacio,
    toFormValues,
    toProductoRequest,
} from "@/schemas/productoSchema"
import { productoService } from "@/services/productoService"
import { applyServerErrors, getUserMessage } from "@/utils/apiError"
import ProductoForm from "@/features/productos/components/ProductoForm"

// Componente CONTENEDOR del formulario: sabe de la API.
//   - productoId = null  -> registrar (POST)
//   - productoId = 12    -> editar (GET para cargar + PUT para guardar)
// Carga los catálogos y el producto, guarda, sube la imagen,
// traduce los errores del servidor y avisa al padre con onSaved().
export default function ProductoFormDialog({ productoId, onClose, onSaved }) {
    const esEdicion = productoId != null

    const catalogos = useCatalogos()
    const detalle = useProducto(productoId)

    const loading = catalogos.loading || detalle.loading
    const error = catalogos.error ?? detalle.error

    async function guardar(valores, setError) {
        const body = toProductoRequest(valores)

        try {
            // 1. Guardar los datos (JSON). POST para registrar, PUT para editar.
            const guardado = esEdicion
                ? await productoService.update(productoId, body)
                : await productoService.create(body)
            const id = guardado?.idProduct ?? productoId

            // 2. La imagen viaja aparte (multipart/form-data). Si falla, el
            //    producto ya quedó guardado: se avisa sin deshacer lo anterior.
            try {
                if (valores.imagen) {
                    await productoService.uploadImage(id, valores.imagen)
                } else if (valores.quitarImagen) {
                    await productoService.removeImage(id)
                }
            } catch (errorImagen) {
                toast.warning(`El producto se guardó, pero la imagen no: ${getUserMessage(errorImagen)}`)
            }

            toast.success(
                esEdicion
                    ? `Producto «${body.productName}» actualizado.`
                    : `Producto «${body.productName}» registrado.`
            )
            onSaved()
        } catch (err) {
            manejarError(err, setError)
        }
    }

    function manejarError(err, setError) {
        // 400 ValidationProblemDetails: cada error va debajo de su campo.
        if (applyServerErrors(err, setError, CAMPOS_PRODUCTO)) {
            toast.error("Revise los campos marcados en rojo.")
            return
        }
        // 409: el nombre ya existe. Se marca el campo y se avisa.
        if (err.status === 409) {
            setError("productName", { type: "server", message: err.message })
            toast.error(err.message)
            return
        }
        // 404: otro usuario lo desactivó mientras se editaba.
        if (err.status === 404) {
            toast.error(err.message)
            onSaved() // cierra y refresca el listado
            return
        }
        // 401, 403, 500 o sin conexión: mensaje general.
        toast.error(getUserMessage(err))
    }

    return (
        <Dialog open onOpenChange={(abierto) => !abierto && onClose()}>
            <DialogContent className="max-h-[90svh] overflow-y-auto sm:max-w-2xl md:max-w-4xl">
                <DialogHeader>
                    <DialogTitle>{esEdicion ? "Editar producto" : "Nuevo producto"}</DialogTitle>
                    <DialogDescription>
                        {esEdicion
                            ? "Modifique los datos y presione Guardar cambios."
                            : "Complete los datos del producto. La imagen es opcional."}
                    </DialogDescription>
                </DialogHeader>

                {error ? (
                    <EstadoError error={error} />
                ) : loading ? (
                    <FormularioSkeleton />
                ) : (
                    <ProductoForm
                        defaultValues={esEdicion ? toFormValues(detalle.producto) : productoVacio}
                        catalogos={catalogos.catalogos}
                        imagenActual={detalle.producto?.imageUrl}
                        submitLabel={esEdicion ? "Guardar cambios" : "Registrar"}
                        onSubmit={guardar}
                        onCancel={onClose}
                    />
                )}
            </DialogContent>
        </Dialog>
    )
}

function FormularioSkeleton() {
    return (
        <div className="grid gap-4">
            <Skeleton className="h-9 w-full" />
            <Skeleton className="h-20 w-full" />
            <div className="grid gap-4 sm:grid-cols-2">
                <Skeleton className="h-9" />
                <Skeleton className="h-9" />
                <Skeleton className="h-9" />
                <Skeleton className="h-9" />
            </div>
            <Skeleton className="h-16 w-full" />
        </div>
    )
}
