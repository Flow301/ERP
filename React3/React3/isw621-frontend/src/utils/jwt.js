import { jwtDecode } from "jwt-decode"

// Lee los claims del JWT para que la INTERFAZ sepa quién inició sesión.
// jwtDecode solo decodifica (Base64Url): NO verifica la firma, porque la
// clave secreta está en el servidor. Por eso estos datos sirven para decidir
// qué mostrar, nunca para autorizar: eso lo sigue haciendo la API.
//
// Claims que genera la API (clase 9-1, MapInboundClaims = false):
//   sub = id del usuario, name = login, fullName, role, exp = vencimiento
export function getUserFromToken(token) {
    if (!token) return null
    try {
        const claims = jwtDecode(token)
        return {
            idUser: claims.sub,
            login: claims.name,
            fullName: claims.fullName ?? claims.name,
            role: claims.role,
            // exp viene en SEGUNDOS desde 1970; Date.now() trabaja en milisegundos.
            expiresAt: claims.exp ? claims.exp * 1000 : null,
        }
    } catch {
        return null // token mal formado
    }
}

export function isExpired(user) {
    return !user?.expiresAt || user.expiresAt <= Date.now()
}
