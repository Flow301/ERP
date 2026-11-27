import * as z from "zod"

// Reglas del formulario de Usuario. Reflejan las validaciones de
// UserCreateDto y UserUpdateDto en la API.
// Hay DOS esquemas porque registrar y editar piden datos distintos:
// el login y la contraseña solo se definen al registrar.

const camposComunes = {
    fullName: z
        .string()
        .trim()
        .min(3, "El nombre debe tener al menos 3 caracteres.")
        .max(100, "El nombre no puede superar 100 caracteres."),
    email: z
        .string()
        .trim()
        .min(1, "El correo es requerido.")
        .max(100, "El correo no puede superar 100 caracteres.")
        .pipe(z.email("Ingrese un correo válido.")),
    idRole: z
        .string()
        .min(1, "Seleccione un rol.")
        .pipe(z.coerce.number().int().min(1)),
}

// Editar: solo nombre, correo y rol.
export const editarUsuarioSchema = z.object(camposComunes)

// Registrar: además el login y la contraseña con su confirmación.
export const crearUsuarioSchema = z
    .object({
        ...camposComunes,
        login: z
            .string()
            .trim()
            .min(3, "El usuario debe tener al menos 3 caracteres.")
            .max(50, "El usuario no puede superar 50 caracteres.")
            .regex(/^[a-zA-Z0-9._-]+$/, "Use solo letras, números, punto, guion o guion bajo, sin espacios."),
        password: z
            .string()
            .min(8, "La contraseña debe tener al menos 8 caracteres.")
            .max(100, "La contraseña no puede superar 100 caracteres.")
            .regex(/[A-Z]/, "Debe incluir al menos una letra mayúscula.")
            .regex(/[a-z]/, "Debe incluir al menos una letra minúscula.")
            .regex(/[0-9]/, "Debe incluir al menos un número."),
        confirmarPassword: z.string().min(1, "Confirme la contraseña."),
    })
    // Regla que compara DOS campos: se valida sobre el objeto completo y el
    // error se coloca en confirmarPassword con "path".
    .refine((datos) => datos.password === datos.confirmarPassword, {
        message: "Las contraseñas no coinciden.",
        path: ["confirmarPassword"],
    })

// Campos que pueden recibir errores 400 del servidor.
export const CAMPOS_USUARIO = ["login", "fullName", "email", "password", "idRole"]

export const usuarioVacio = {
    login: "",
    fullName: "",
    email: "",
    password: "",
    confirmarPassword: "",
    idRole: "",
}

// Fila del listado (GET /api/User) -> valores del formulario de edición.
export function toUsuarioFormValues(usuario) {
    return {
        fullName: usuario.fullName ?? "",
        email: usuario.email ?? "",
        idRole: String(usuario.idRole ?? ""),
    }
}

// Valores validados -> cuerpo JSON que espera la API.
// confirmarPassword nunca se envía: solo existe en el formulario.
export function toCrearUsuarioRequest(valores) {
    return {
        login: valores.login,
        fullName: valores.fullName,
        email: valores.email,
        password: valores.password,
        idRole: valores.idRole,
    }
}

// El PUT también recibe el estado: al editar se conserva el que tenía.
export function toEditarUsuarioRequest(valores, status) {
    return {
        fullName: valores.fullName,
        email: valores.email,
        idRole: valores.idRole,
        status,
    }
}
