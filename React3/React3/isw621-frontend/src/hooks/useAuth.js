import { useContext } from "react"
import { AuthContext } from "@/context/authContext"

// Acceso al usuario autenticado desde cualquier componente:
//   const { user, isAuthenticated, login, logout, hasRole } = useAuth()
export function useAuth() {
    const context = useContext(AuthContext)
    if (!context) {
        throw new Error("useAuth debe usarse dentro de <AuthProvider>.")
    }
    return context
}
