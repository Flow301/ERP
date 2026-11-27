// Único lugar de la aplicación que sabe DÓNDE se guarda el JWT.
//
// localStorage   -> la sesión sobrevive a cerrar la pestaña y el navegador.
// sessionStorage -> la sesión termina al cerrar la pestaña (más seguro en
//                   computadoras compartidas, como las del laboratorio).
// Para cambiar de uno a otro basta con cambiar la constante STORAGE.
//
// En ambos casos JavaScript puede leer el token: si la página sufre un XSS,
// el atacante también puede leerlo. La alternativa más segura es una cookie
// httpOnly enviada por el servidor (clase 8-2), que JavaScript no puede leer.

const STORAGE = localStorage
export const TOKEN_KEY = "isw621.token"

export const tokenStorage = {
  get() {
    try {
      return STORAGE.getItem(TOKEN_KEY)
    } catch {
      return null
    }
  },

  set(token) {
    try {
      STORAGE.setItem(TOKEN_KEY, token)
    } catch {
      // Almacenamiento no disponible (modo privado, bloqueado, etc.)
    }
  },

  clear() {
    try {
      STORAGE.removeItem(TOKEN_KEY)
    } catch {
      // Sin acción
    }
  },
}
