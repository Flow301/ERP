import { httpClient } from "@/api/httpClient"
// Servicio de Usuario (UserController, policy AdminOnly).
// Mismo patrón que productoService: un método por endpoint y se devuelve
// el contenido de "data" del Result Pattern.
export const usuarioService = {
    // GET /api/User  ->  data: [{ idUser, login, fullName, email, idRole, roleName, status }]
    // Devuelve TODOS los usuarios (activos e inactivos): son pocos registros,
    // así que la búsqueda y los filtros se aplican en el cliente.
    async getAll(options) {
        const result = await httpClient.get("User", options)
        return result.data ?? []
    },

    // POST /api/User   { login, fullName, email, password, idRole }
    // La API guarda el hash BCrypt de la contraseña, nunca el texto.
    async create(usuario) {
        const result = await httpClient.post("User", usuario)
        return result.data
    },

    // PUT /api/User/{id}   { fullName, email, idRole, status }
    // Igual que Supplier: el PUT recibe también el estado.
    // El login y la contraseña no se cambian aquí.
    async update(id, usuario) {
        const result = await httpClient.put(`User/${id}`, usuario)
        return result.data
    },

    // Activar o desactivar: es el mismo PUT con los datos actuales de la fila
    // y el estado nuevo. Un usuario inactivo no puede iniciar sesión.
    async changeStatus(usuario, status) {
        return this.update(usuario.idUser, {
            fullName: usuario.fullName,
            email: usuario.email,
            idRole: usuario.idRole,
            status,
        })
    },

    // GET /api/Role  ->  data: [{ idRole, roleName }]
    async getRoles(options) {
        const result = await httpClient.get("Role", options)
        return result.data ?? []
    },
}
