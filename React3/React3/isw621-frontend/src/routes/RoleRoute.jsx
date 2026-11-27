import { Navigate, Outlet } from "react-router"
import { useAuth } from "@/hooks/useAuth"

// Restringe un grupo de rutas a ciertos roles:
//   { element: <RoleRoute roles={[ROLES.ADMINISTRADOR]} />, children: [...] }
// Va DENTRO de ProtectedRoute: aquí ya se sabe que hay sesión.
// Solo protege la INTERFAZ: la API vuelve a verificar el rol en cada petición.
export default function RoleRoute({ roles }) {
    const { hasRole } = useAuth()

    if (!hasRole(...roles)) {
        return <Navigate to="/sin-permisos" replace />
    }

    return <Outlet />
}
