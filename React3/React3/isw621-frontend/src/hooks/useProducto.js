import { useEffect, useState } from "react"
import { productoService } from "@/services/productoService"

// Hook para el detalle de un Producto (GET /api/Product/{id}).
// Sigue el mismo patrón que useProductos.
// Si id es null no hace la petición (por ejemplo, al registrar un producto nuevo).
export function useProducto(id) {
    const [resultado, setResultado] = useState({ id: null, producto: null, error: null })

    useEffect(() => {
        if (id == null) return

        const controller = new AbortController()

        productoService
            .getById(id, { signal: controller.signal })
            .then((producto) => setResultado({ id, producto, error: null }))
            .catch((error) => {
                if (error.name !== "AbortError") {
                    setResultado({ id, producto: null, error })
                }
            })

        return () => controller.abort()
    }, [id])

    const loading = id != null && resultado.id !== id

    return {
        producto: loading ? null : resultado.producto,
        error: loading ? null : resultado.error,
        loading,
    }
}
