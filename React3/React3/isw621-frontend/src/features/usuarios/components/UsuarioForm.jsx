import { Controller, useForm } from "react-hook-form"
import { zodResolver } from "@hookform/resolvers/zod"
import { Loader2 } from "lucide-react"
import { Button } from "@/components/ui/button"
import {
    Field,
    FieldDescription,
    FieldError,
    FieldGroup,
    FieldLabel,
} from "@/components/ui/field"
import { Input } from "@/components/ui/input"
import {
    Select,
    SelectContent,
    SelectItem,
    SelectTrigger,
    SelectValue,
} from "@/components/ui/select"
import { crearUsuarioSchema, editarUsuarioSchema } from "@/schemas/usuarioSchema"

// Formulario de Usuario (PRESENTACIÓN). Mismo patrón que ProductoForm:
// recibe valores iniciales y listas por props y entrega los datos validados
// al padre con onSubmit(valores, setError).
// La diferencia con Producto: registrar y editar usan ESQUEMAS distintos,
// porque el login y la contraseña solo se definen al registrar.
export default function UsuarioForm({
    esEdicion,
    login,
    defaultValues,
    roles,
    rolBloqueado = false,
    submitLabel,
    onSubmit,
    onCancel,
}) {
    const {
        control,
        handleSubmit,
        setError,
        formState: { errors, isSubmitting },
    } = useForm({
        resolver: zodResolver(esEdicion ? editarUsuarioSchema : crearUsuarioSchema),
        defaultValues,
    })

    const enviar = handleSubmit((valores) => onSubmit(valores, setError))

    // Campo de texto con etiqueta y error: evita repetir el mismo bloque.
    const campo = (name, label, props = {}) => (
        <Controller
            name={name}
            control={control}
            render={({ field, fieldState }) => (
                <Field data-invalid={fieldState.invalid}>
                    <FieldLabel htmlFor={name}>{label}</FieldLabel>
                    <Input {...field} id={name} aria-invalid={fieldState.invalid} {...props} />
                    {fieldState.invalid && <FieldError errors={[fieldState.error]} />}
                </Field>
            )}
        />
    )

    return (
        <form onSubmit={enviar} noValidate>
            <FieldGroup>
                {esEdicion ? (
                    <Field>
                        <FieldLabel htmlFor="login">Usuario</FieldLabel>
                        <Input id="login" value={login} disabled />
                        <FieldDescription>El nombre de usuario no se puede cambiar.</FieldDescription>
                    </Field>
                ) : (
                    campo("login", "Usuario", { autoComplete: "off", placeholder: "vendedor4" })
                )}

                {campo("fullName", "Nombre completo")}
                {campo("email", "Correo", { type: "email", autoComplete: "off" })}

                <Controller
                    name="idRole"
                    control={control}
                    render={({ field, fieldState }) => (
                        <Field data-invalid={fieldState.invalid}>
                            <FieldLabel htmlFor="idRole">Rol</FieldLabel>
                            <Select value={field.value} onValueChange={field.onChange} disabled={rolBloqueado}>
                                <SelectTrigger id="idRole" aria-invalid={fieldState.invalid} className="w-full">
                                    <SelectValue placeholder="Seleccione..." />
                                </SelectTrigger>
                                <SelectContent>
                                    {roles.map((rol) => (
                                        <SelectItem key={rol.idRole} value={String(rol.idRole)}>
                                            {rol.roleName}
                                        </SelectItem>
                                    ))}
                                </SelectContent>
                            </Select>
                            {rolBloqueado && (
                                <FieldDescription>No puede cambiar su propio rol.</FieldDescription>
                            )}
                            {fieldState.invalid && <FieldError errors={[fieldState.error]} />}
                        </Field>
                    )}
                />

                {!esEdicion && (
                    <div className="grid gap-6 sm:grid-cols-2">
                        {campo("password", "Contraseña", { type: "password", autoComplete: "new-password" })}
                        {campo("confirmarPassword", "Confirmar contraseña", {
                            type: "password",
                            autoComplete: "new-password",
                        })}
                    </div>
                )}

                {errors.root && (
                    <p className="rounded-md bg-destructive/10 px-3 py-2 text-sm text-destructive">
                        {errors.root.message}
                    </p>
                )}

                <div className="flex justify-end gap-2">
                    <Button type="button" variant="outline" onClick={onCancel} disabled={isSubmitting}>
                        Cancelar
                    </Button>
                    <Button type="submit" disabled={isSubmitting}>
                        {isSubmitting && <Loader2 className="animate-spin" />}
                        {isSubmitting ? "Guardando..." : submitLabel}
                    </Button>
                </div>
            </FieldGroup>
        </form>
    )
}
