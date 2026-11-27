import { useEffect, useState } from "react"
import { usuarioService } from "@/services/usuarioService"

// Lista de roles para el Select del formulario (GET /api/Role).
export function useRoles() {
    const [resultado, setResultado] = useState({ cargado: false, roles: [], error: null })

    useEffect(() => {
        const controller = new AbortController()

        usuarioService
            .getRoles({ signal: controller.signal })
            .then((roles) => setResultado({ cargado: true, roles, error: null }))
            .catch((error) => {
                if (error.name !== "AbortError") {
                    setResultado({ cargado: true, roles: [], error })
                }
            })

        return () => controller.abort()
    }, [])

    return { roles: resultado.roles, error: resultado.error, loading: !resultado.cargado }
}
