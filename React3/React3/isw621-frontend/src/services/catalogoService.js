import { httpClient } from "@/api/httpClient"

// Catálogos que necesita el formulario de Producto para sus listas.
// En la API son endpoints solo para el rol Administrador (policy AdminOnly).
export const catalogoService = {
    // GET /api/Category  ->  data: [{ idCategory, categoryName }]
    async getCategorias(options) {
        const result = await httpClient.get("Category", options)
        return result.data ?? []
    },

    // GET /api/Warehouse  ->  data: [{ idWarehouse, warehouseName, address }]
    async getBodegas(options) {
        const result = await httpClient.get("Warehouse", options)
        return result.data ?? []
    },

    // GET /api/Supplier  ->  data: [{ idSupplier, supplierName, legalEntityNumber, status }]
    async getProveedores(options) {
        const result = await httpClient.get("Supplier", options)
        return result.data ?? []
    },
}
