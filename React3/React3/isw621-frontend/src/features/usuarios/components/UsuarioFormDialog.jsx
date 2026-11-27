import { toast } from "sonner"
import {
    Dialog,
    DialogContent,
    DialogDescription,
    DialogHeader,
    DialogTitle,
} from "@/components/ui/dialog"
import { Skeleton } from "@/components/ui/skeleton"
import EstadoError from "@/components/shared/EstadoError"
import { useAuth } from "@/hooks/useAuth"
import { useRoles } from "@/hooks/useRoles"
import {
    CAMPOS_USUARIO,
    toCrearUsuarioRequest,
    toEditarUsuarioRequest,
    toUsuarioFormValues,
    usuarioVacio,
} from "@/schemas/usuarioSchema"
import { usuarioService } from "@/services/usuarioService"
import { applyServerErrors, getUserMessage } from "@/utils/apiError"
import UsuarioForm from "@/features/usuarios/components/UsuarioForm"

// CONTENEDOR del formulario de Usuario: mismo patrón que ProductoFormDialog.
//   - usuario = null -> registrar (POST)
//   - usuario = fila del listado -> editar (PUT)
// A diferencia de Producto, la fila del listado ya trae todos los datos que
// se editan (nombre, correo, rol y estado): no hace falta pedir el detalle.
export default function UsuarioFormDialog({ usuario, onClose, onSaved }) {
    const esEdicion = usuario != null
    const { user } = useAuth()

    const { roles, loading, error } = useRoles()

    // El administrador no puede quitarse su propio rol desde la interfaz.
    const esUsuarioActual = esEdicion && String(usuario.idUser) === String(user?.idUser)

    async function guardar(valores, setError) {
        try {
            if (esEdicion) {
                await usuarioService.update(usuario.idUser, toEditarUsuarioRequest(valores, usuario.status))
                toast.success(`Usuario «${usuario.login}» actualizado.`)
            } else {
                await usuarioService.create(toCrearUsuarioRequest(valores))
                toast.success(`Usuario «${valores.login}» registrado.`)
            }
            onSaved()
        } catch (err) {
            // 400: errores por campo (ValidationProblemDetails o Result con diccionario).
            if (applyServerErrors(err, setError, CAMPOS_USUARIO)) {
                toast.error("Revise los campos marcados en rojo.")
                return
            }
            // 409: login o correo repetido. El detail de la API dice cuál.
            if (err.status === 409) {
                setError("root", { type: "server", message: err.message })
                toast.error(err.message)
                return
            }
            if (err.status === 404) {
                toast.error(err.message)
                onSaved()
                return
            }
            toast.error(getUserMessage(err))
        }
    }

    return (
        <Dialog open onOpenChange={(abierto) => !abierto && onClose()}>
            <DialogContent className="max-h-[90svh] overflow-y-auto sm:max-w-lg">
                <DialogHeader>
                    <DialogTitle>{esEdicion ? "Editar usuario" : "Nuevo usuario"}</DialogTitle>
                    <DialogDescription>
                        {esEdicion
                            ? "Modifique el nombre, el correo o el rol."
                            : "La contraseña debe tener al menos 8 caracteres, una mayúscula, una minúscula y un número."}
                    </DialogDescription>
                </DialogHeader>

                {error ? (
                    <EstadoError error={error} />
                ) : loading ? (
                    <div className="grid gap-4">
                        <Skeleton className="h-9 w-full" />
                        <Skeleton className="h-9 w-full" />
                        <Skeleton className="h-9 w-full" />
                        <Skeleton className="h-9 w-full" />
                    </div>
                ) : (
                    <UsuarioForm
                        esEdicion={esEdicion}
                        login={usuario?.login}
                        defaultValues={esEdicion ? toUsuarioFormValues(usuario) : usuarioVacio}
                        roles={roles}
                        rolBloqueado={esUsuarioActual}
                        submitLabel={esEdicion ? "Guardar cambios" : "Registrar"}
                        onSubmit={guardar}
                        onCancel={onClose}
                    />
                )}
            </DialogContent>
        </Dialog>
    )
}
