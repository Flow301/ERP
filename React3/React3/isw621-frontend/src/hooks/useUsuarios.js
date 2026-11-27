import { useEffect, useState } from "react"
import { usuarioService } from "@/services/usuarioService"

// Listado de usuarios: mismo patrón que useProductos (loading calculado,
// AbortController y reload para el refetch después de cada operación).
export function useUsuarios() {
    const [reloadCount, setReloadCount] = useState(0)
    const [resultado, setResultado] = useState({ key: null, data: null, error: null })

    useEffect(() => {
        const controller = new AbortController()

        usuarioService
            .getAll({ signal: controller.signal })
            .then((data) => setResultado({ key: reloadCount, data, error: null }))
            .catch((error) => {
                if (error.name !== "AbortError") {
                    setResultado({ key: reloadCount, data: null, error })
                }
            })

        return () => controller.abort()
    }, [reloadCount])

    const loading = resultado.key !== reloadCount

    return {
        usuarios: loading ? null : resultado.data,
        error: loading ? null : resultado.error,
        loading,
        reload: () => setReloadCount((n) => n + 1),
    }
}
