import { Navigate, Outlet, useLocation } from "react-router"
import { useAuth } from "@/hooks/useAuth"

// Exige una sesión iniciada. Si no hay usuario, envía al login y, salvo que
// la persona haya cerrado la sesión a propósito, recuerda la página que se
// quería abrir para volver a ella después de ingresar.
export default function ProtectedRoute() {
    const { isAuthenticated, recordarPagina } = useAuth()
    const location = useLocation()

    if (!isAuthenticated) {
        const state = recordarPagina ? { from: location.pathname + location.search } : undefined
        return <Navigate to="/login" replace state={state} />
    }

    return <Outlet />
}
