// Nombres de los roles tal como están en la tabla Role y en el claim "role".
// Se usan constantes para no repetir textos sueltos en el código.
export const ROLES = {
    ADMINISTRADOR: "Administrador",
    VENDEDOR: "Vendedor",
    CAJERO: "Cajero",
}

// Grupos de roles, iguales a las policies de la API (clase 9-2).
export const ROLES_PRODUCTOS = [ROLES.ADMINISTRADOR, ROLES.VENDEDOR] // ProductManagers
