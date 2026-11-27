import { httpClient } from "@/api/httpClient"

// Servicio de Producto: un método por endpoint de la API.
// Es la "traducción" entre la API y la aplicación: si la API cambia una
// ruta, un parámetro o el formato de la respuesta, solo se modifica aquí.
export const productoService = {
    // GET /api/Product/search?name=&status=&sortBy=&sortDirection=&pageNumber=&pageSize=
    // Query strings: búsqueda, filtro, orden y paginación (clase 6-2).
    // Todos los parámetros son opcionales; httpClient omite los vacíos.
    async getAll(filtros, options) {
        const result = await httpClient.get("Product/search", {
            params: {
                name: filtros.search,
                status: filtros.status,
                sortBy: filtros.sortBy,
                sortDirection: filtros.sortDirection,
                pageNumber: filtros.page,
                pageSize: filtros.pageSize,
            },
            ...options,
        })

        // La API responde con el Result Pattern:
        //   { isSuccess, data: [...], pageNumber, pageSize, totalRecords, totalPages }
        // Se convierte al formato que usan los componentes.
        return {
            items: result.data ?? [],
            page: result.pageNumber ?? filtros.page,
            pageSize: result.pageSize ?? filtros.pageSize,
            totalCount: result.totalRecords ?? 0,
            totalPages: result.totalPages ?? 0,
        }
    },

    // GET /api/Product/{id}
    // Route param: el id forma parte de la ruta. El producto viene en "data".
    async getById(id, options) {
        const result = await httpClient.get(`Product/${id}`, options)
        return result.data
    },

    // ---------- Escritura (clase 10-2) ----------

    // POST /api/Product   cuerpo JSON: ProductCreateDto
    // Respuesta 201: el producto creado (con su idProduct) dentro de "data".
    async create(producto) {
        const result = await httpClient.post("Product", producto)
        return result.data
    },

    // PUT /api/Product/{id}   route param (qué producto) + cuerpo JSON (datos nuevos)
    // El id viaja en la ruta, nunca en el cuerpo.
    async update(id, producto) {
        const result = await httpClient.put(`Product/${id}`, producto)
        return result.data
    },

    // DELETE /api/Product/{id}   eliminación lógica: la API cambia Status a false.
    async remove(id) {
        const result = await httpClient.delete(`Product/${id}`)
        return result.data
    },

    // POST /api/Product/{id}/image   multipart/form-data con el campo "file".
    // No se agrega Content-Type: el navegador lo pone con su "boundary".
    async uploadImage(id, archivo) {
        const formData = new FormData()
        formData.append("file", archivo)
        const result = await httpClient.post(`Product/${id}/image`, formData)
        return result.data
    },

    // DELETE /api/Product/{id}/image   quita la imagen; el producto se conserva.
    async removeImage(id) {
        const result = await httpClient.delete(`Product/${id}/image`)
        return result.data
    },
}
