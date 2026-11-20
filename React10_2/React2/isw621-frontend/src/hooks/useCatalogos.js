import { useEffect, useState } from "react"
import { catalogoService } from "@/services/catalogoService"

// Carga las tres listas del formulario EN PARALELO con Promise.all:
// las tres peticiones salen al mismo tiempo y se espera a que terminen todas.
// Si una falla, falla el conjunto y se muestra un solo error.
export function useCatalogos() {
    const [resultado, setResultado] = useState({ cargado: false, catalogos: null, error: null })

    useEffect(() => {
        const controller = new AbortController()
        const options = { signal: controller.signal }

        Promise.all([
            catalogoService.getCategorias(options),
            catalogoService.getBodegas(options),
            catalogoService.getProveedores(options),
        ])
            .then(([categorias, bodegas, proveedores]) =>
                setResultado({ cargado: true, catalogos: { categorias, bodegas, proveedores }, error: null })
            )
            .catch((error) => {
                if (error.name !== "AbortError") {
                    setResultado({ cargado: true, catalogos: null, error })
                }
            })

        return () => controller.abort()
    }, [])

    return {
        catalogos: resultado.catalogos,
        error: resultado.error,
        loading: !resultado.cargado,
    }
}
