import { createContext } from "react"

// Contexto de autenticación. Va en su propio archivo (sin componentes)
// para que Fast Refresh funcione: AuthProvider.jsx solo exporta un componente.
export const AuthContext = createContext(null)
