import * as z from "zod"

// Reglas del formulario de Producto. Reflejan las validaciones del backend
// (clase 5-2 y ProductCreateDto / ProductUpdateDto en Scalar).
// Los inputs devuelven TEXTO; z.coerce.number() lo convierte a número.

const MAX_IMAGEN = 2 * 1024 * 1024 // 2 MB, igual que la API
const TIPOS_IMAGEN = ["image/jpeg", "image/png", "image/webp"]

// Número requerido: primero se valida que no esté vacío (mensaje claro)
// y luego se convierte a número con sus reglas.
const numeroRequerido = (mensajeRequerido, reglas) =>
    z.string().trim().min(1, mensajeRequerido).pipe(reglas)

export const productoSchema = z.object({
    productName: z
        .string()
        .trim()
        .min(3, "El nombre debe tener al menos 3 caracteres.")
        .max(100, "El nombre no puede superar 100 caracteres."),
    description: z
        .string()
        .trim()
        .min(1, "La descripción es requerida.")
        .max(500, "La descripción no puede superar 500 caracteres."),
    price: numeroRequerido(
        "El precio es requerido.",
        z.coerce
            .number({ error: "Ingrese un precio válido." })
            .min(0.01, "El precio debe ser mayor a 0.")
            .max(999999.99, "El precio no puede superar 999 999,99.")
    ),
    stockQuantity: numeroRequerido(
        "La cantidad en stock es requerida.",
        z.coerce
            .number({ error: "Ingrese una cantidad válida." })
            .int("La cantidad debe ser un número entero.")
            .min(0, "La cantidad no puede ser negativa.")
    ),
    idCategory: numeroRequerido("Seleccione una categoría.", z.coerce.number().int().min(1)),
    idWarehouse: numeroRequerido("Seleccione una bodega.", z.coerce.number().int().min(1)),
    supplierIds: z.array(z.number()).min(1, "Seleccione al menos un proveedor."),
    // La imagen no viaja en el JSON: se sube aparte con FormData.
    imagen: z
        .instanceof(File)
        .refine((archivo) => archivo.size <= MAX_IMAGEN, "La imagen no puede superar 2 MB.")
        .refine(
            (archivo) => TIPOS_IMAGEN.includes(archivo.type),
            "Formato no permitido. Use JPG, PNG o WEBP."
        )
        .nullable(),
    quitarImagen: z.boolean(),
})

// Campos que pueden recibir errores del servidor (ValidationProblemDetails).
export const CAMPOS_PRODUCTO = [
    "productName",
    "description",
    "price",
    "stockQuantity",
    "idCategory",
    "idWarehouse",
    "supplierIds",
]

// Valores iniciales para REGISTRAR: todo vacío.
export const productoVacio = {
    productName: "",
    description: "",
    price: "",
    stockQuantity: "",
    idCategory: "",
    idWarehouse: "",
    supplierIds: [],
    imagen: null,
    quitarImagen: false,
}

// Valores iniciales para EDITAR: se convierte el detalle de la API
// (ProductDetailDto) al formato del formulario (textos e Ids).
export function toFormValues(producto) {
    return {
        productName: producto.productName ?? "",
        description: producto.description ?? "",
        price: String(producto.price ?? ""),
        stockQuantity: String(producto.stockQuantity ?? ""),
        idCategory: String(producto.category?.idCategory ?? ""),
        idWarehouse: String(producto.warehouse?.idWarehouse ?? ""),
        supplierIds: producto.suppliers?.map((proveedor) => proveedor.idSupplier) ?? [],
        imagen: null,
        quitarImagen: false,
    }
}

// Cuerpo JSON que espera la API (POST y PUT). Se arma a partir de los
// valores ya validados por Zod, que llegan convertidos a número.
export function toProductoRequest(valores) {
    return {
        productName: valores.productName,
        description: valores.description,
        price: valores.price,
        stockQuantity: valores.stockQuantity,
        idCategory: valores.idCategory,
        idWarehouse: valores.idWarehouse,
        supplierIds: valores.supplierIds,
    }
}
