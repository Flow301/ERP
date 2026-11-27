import { Outlet } from "react-router"
import AuthProvider from "@/context/AuthProvider"

// Ruta raíz: envuelve TODAS las pantallas con AuthProvider.
// Va dentro del router porque AuthProvider usa useNavigate().
export default function RootLayout() {
    return (
        <AuthProvider>
            <Outlet />
        </AuthProvider>
    )
}
