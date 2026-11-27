import { useCallback, useEffect, useMemo, useState } from "react"
import { useNavigate } from "react-router"
import { setAuthHandlers } from "@/api/httpClient"
import { AuthContext } from "@/context/authContext"
import { authService } from "@/services/authService"
import { getUserFromToken, isExpired } from "@/utils/jwt"
import { TOKEN_KEY, tokenStorage } from "@/utils/tokenStorage"

const MENSAJE_SESION_VENCIDA = "Su sesión expiró o no es válida. Inicie sesión nuevamente."
const MAX_TIMEOUT = 2147483647 // límite de setTimeout (unos 24 días)

// Estado inicial: si hay un token guardado y no ha vencido, la sesión continúa
// (persistencia del login). Si venció, se borra.
function leerSesionGuardada() {
    const user = getUserFromToken(tokenStorage.get())
    if (user && !isExpired(user)) return user
    tokenStorage.clear()
    return null
}

// Proveedor del usuario autenticado: estado GLOBAL de la aplicación.
// Cualquier componente lo lee con useAuth(), sin pasar props por cada nivel.
export default function AuthProvider({ children }) {
    const navigate = useNavigate()
    const [user, setUser] = useState(leerSesionGuardada)
    // Motivo del último cierre de sesión (por ejemplo, token vencido) para
    // mostrarlo en el login.
    const [aviso, setAviso] = useState(null)
    // ¿ProtectedRoute debe recordar la página pedida? (ver logout)
    const [recordarPagina, setRecordarPagina] = useState(true)

    const login = useCallback(async (usuario, password) => {
        await authService.login(usuario, password) // guarda el token
        const nuevo = getUserFromToken(tokenStorage.get())
        setAviso(null)
        setRecordarPagina(true)
        setUser(nuevo)
        return nuevo
    }, [])

    // Cierra la sesión. No navega: al quedar user en null, ProtectedRoute
    // envía al login.
    //   - Con motivo (token vencido o inválido): se recuerda la página actual
    //     para que el mismo usuario vuelva a ella al ingresar de nuevo.
    //   - Sin motivo ("Cerrar sesión"): no se recuerda; la próxima persona que
    //     ingrese no debe caer en la pantalla del usuario anterior.
    const logout = useCallback((motivo = null) => {
        authService.logout()
        setAviso(motivo)
        setRecordarPagina(Boolean(motivo))
        setUser(null)
    }, [])

    const hasRole = useCallback((...roles) => user !== null && roles.includes(user.role), [user])

    // Interceptor de respuesta: lo que debe hacer httpClient ante 401 y 403.
    useEffect(() => {
        setAuthHandlers({
            onUnauthorized: () => logout(MENSAJE_SESION_VENCIDA),
            onForbidden: () => navigate("/sin-permisos"),
        })
        return () => setAuthHandlers({ onUnauthorized: null, onForbidden: null })
    }, [logout, navigate])

    // Cierre automático cuando llega la hora de vencimiento (claim exp),
    // aunque el usuario no haga ninguna petición.
    useEffect(() => {
        if (!user?.expiresAt) return
        const restante = Math.min(Math.max(user.expiresAt - Date.now(), 0), MAX_TIMEOUT)
        const id = setTimeout(() => logout(MENSAJE_SESION_VENCIDA), restante)
        return () => clearTimeout(id)
    }, [user, logout])

    // Varias pestañas: si en otra pestaña se cierra la sesión (se borra el
    // token), esta también la cierra. El evento "storage" solo llega a las
    // OTRAS pestañas.
    useEffect(() => {
        function alCambiarStorage(event) {
            if (event.key === TOKEN_KEY && !event.newValue) logout()
        }
        window.addEventListener("storage", alCambiarStorage)
        return () => window.removeEventListener("storage", alCambiarStorage)
    }, [logout])

    const value = useMemo(
        () => ({ user, isAuthenticated: user !== null, aviso, recordarPagina, login, logout, hasRole }),
        [user, aviso, recordarPagina, login, logout, hasRole]
    )

    return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}
