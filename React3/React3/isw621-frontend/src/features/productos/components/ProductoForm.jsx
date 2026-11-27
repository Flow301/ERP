import { useEffect, useMemo } from "react"
import { Controller, useForm, useWatch } from "react-hook-form"
import { zodResolver } from "@hookform/resolvers/zod"
import { Loader2 } from "lucide-react"
import { Button } from "@/components/ui/button"
import { Checkbox } from "@/components/ui/checkbox"
import { Field, FieldDescription, FieldError, FieldGroup, FieldLabel } from "@/components/ui/field"
import { Input } from "@/components/ui/input"
import {
    Select,
    SelectContent,
    SelectItem,
    SelectTrigger,
    SelectValue,
} from "@/components/ui/select"
import { Textarea } from "@/components/ui/textarea"
import { productoSchema } from "@/schemas/productoSchema"
import { resolveImageUrl } from "@/utils/format"
import ProveedoresSelector from "@/features/productos/components/ProveedoresSelector"

// Componente de PRESENTACIÓN: dibuja el formulario y valida con Zod.
// No sabe si está registrando o editando, ni llama a la API:
//   - recibe los valores iniciales y las listas por props
//   - entrega los datos validados al padre con onSubmit (callback)
// El mismo componente sirve para crear y para editar.
export default function ProductoForm({
    defaultValues,
    catalogos,
    imagenActual,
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
        resolver: zodResolver(productoSchema),
        defaultValues,
    })

    // Vista previa de la imagen elegida (antes de subirla).
    const archivo = useWatch({ control, name: "imagen" })
    const vistaPrevia = useMemo(() => (archivo ? URL.createObjectURL(archivo) : null), [archivo])
    useEffect(() => {
        // Libera la memoria de la vista previa anterior.
        return () => {
            if (vistaPrevia) URL.revokeObjectURL(vistaPrevia)
        }
    }, [vistaPrevia])

    // El padre recibe setError para colocar los errores del servidor
    // debajo de cada campo (400 / 409).
    const enviar = handleSubmit((valores) => onSubmit(valores, setError))

    return (
        <form onSubmit={enviar} noValidate className="grid gap-6">
            {/* Dos columnas en pantallas medianas: datos a la izquierda,
          proveedores e imagen a la derecha. Así el diálogo casi no necesita scroll. */}
            <div className="grid gap-6 md:grid-cols-2 md:gap-8">
                <FieldGroup className="gap-5">
                    <Controller
                        name="productName"
                        control={control}
                        render={({ field, fieldState }) => (
                            <Field data-invalid={fieldState.invalid}>
                                <FieldLabel htmlFor="productName">Nombre</FieldLabel>
                                <Input {...field} id="productName" aria-invalid={fieldState.invalid} />
                                {fieldState.invalid && <FieldError errors={[fieldState.error]} />}
                            </Field>
                        )}
                    />

                    <Controller
                        name="description"
                        control={control}
                        render={({ field, fieldState }) => (
                            <Field data-invalid={fieldState.invalid}>
                                <FieldLabel htmlFor="description">Descripción</FieldLabel>
                                <Textarea {...field} id="description" rows={2} aria-invalid={fieldState.invalid} />
                                {fieldState.invalid && <FieldError errors={[fieldState.error]} />}
                            </Field>
                        )}
                    />

                    <div className="grid gap-6 sm:grid-cols-2">
                        <Controller
                            name="price"
                            control={control}
                            render={({ field, fieldState }) => (
                                <Field data-invalid={fieldState.invalid}>
                                    <FieldLabel htmlFor="price">Precio (₡)</FieldLabel>
                                    <Input
                                        {...field}
                                        id="price"
                                        type="number"
                                        step="0.01"
                                        min="0"
                                        aria-invalid={fieldState.invalid}
                                    />
                                    {fieldState.invalid && <FieldError errors={[fieldState.error]} />}
                                </Field>
                            )}
                        />

                        <Controller
                            name="stockQuantity"
                            control={control}
                            render={({ field, fieldState }) => (
                                <Field data-invalid={fieldState.invalid}>
                                    <FieldLabel htmlFor="stockQuantity">Stock</FieldLabel>
                                    <Input
                                        {...field}
                                        id="stockQuantity"
                                        type="number"
                                        step="1"
                                        min="0"
                                        aria-invalid={fieldState.invalid}
                                    />
                                    {fieldState.invalid && <FieldError errors={[fieldState.error]} />}
                                </Field>
                            )}
                        />

                        <Controller
                            name="idCategory"
                            control={control}
                            render={({ field, fieldState }) => (
                                <Field data-invalid={fieldState.invalid}>
                                    <FieldLabel htmlFor="idCategory">Categoría</FieldLabel>
                                    <Select value={field.value} onValueChange={field.onChange}>
                                        <SelectTrigger
                                            id="idCategory"
                                            aria-invalid={fieldState.invalid}
                                            className="w-full"
                                        >
                                            <SelectValue placeholder="Seleccione..." />
                                        </SelectTrigger>
                                        <SelectContent>
                                            {catalogos.categorias.map((categoria) => (
                                                <SelectItem key={categoria.idCategory} value={String(categoria.idCategory)}>
                                                    {categoria.categoryName}
                                                </SelectItem>
                                            ))}
                                        </SelectContent>
                                    </Select>
                                    {fieldState.invalid && <FieldError errors={[fieldState.error]} />}
                                </Field>
                            )}
                        />

                        <Controller
                            name="idWarehouse"
                            control={control}
                            render={({ field, fieldState }) => (
                                <Field data-invalid={fieldState.invalid}>
                                    <FieldLabel htmlFor="idWarehouse">Bodega</FieldLabel>
                                    <Select value={field.value} onValueChange={field.onChange}>
                                        <SelectTrigger
                                            id="idWarehouse"
                                            aria-invalid={fieldState.invalid}
                                            className="w-full"
                                        >
                                            <SelectValue placeholder="Seleccione..." />
                                        </SelectTrigger>
                                        <SelectContent>
                                            {catalogos.bodegas.map((bodega) => (
                                                <SelectItem key={bodega.idWarehouse} value={String(bodega.idWarehouse)}>
                                                    {bodega.warehouseName}
                                                </SelectItem>
                                            ))}
                                        </SelectContent>
                                    </Select>
                                    {fieldState.invalid && <FieldError errors={[fieldState.error]} />}
                                </Field>
                            )}
                        />
                    </div>
                </FieldGroup>

                <FieldGroup className="gap-5">
                    <Controller
                        name="supplierIds"
                        control={control}
                        render={({ field, fieldState }) => (
                            <Field data-invalid={fieldState.invalid}>
                                <FieldLabel>Proveedores</FieldLabel>
                                <ProveedoresSelector
                                    proveedores={catalogos.proveedores}
                                    value={field.value}
                                    onChange={field.onChange}
                                    invalid={fieldState.invalid}
                                />
                                {fieldState.invalid && <FieldError errors={[fieldState.error]} />}
                            </Field>
                        )}
                    />

                    <Controller
                        name="imagen"
                        control={control}
                        render={({ field, fieldState }) => (
                            <Field data-invalid={fieldState.invalid}>
                                <FieldLabel htmlFor="imagen">Imagen</FieldLabel>
                                <div className="flex items-center gap-4">
                                    {vistaPrevia || imagenActual ? (
                                        <img
                                            src={vistaPrevia ?? resolveImageUrl(imagenActual)}
                                            alt="Imagen del producto"
                                            className="size-16 rounded-md border object-cover"
                                        />
                                    ) : null}
                                    {/* Un input file no se controla con value: solo se lee el archivo elegido */}
                                    <Input
                                        id="imagen"
                                        type="file"
                                        accept="image/jpeg,image/png,image/webp"
                                        aria-invalid={fieldState.invalid}
                                        onChange={(event) => field.onChange(event.target.files?.[0] ?? null)}
                                    />
                                </div>
                                <FieldDescription>JPG, PNG o WEBP de máximo 2 MB. Es opcional.</FieldDescription>
                                {fieldState.invalid && <FieldError errors={[fieldState.error]} />}
                            </Field>
                        )}
                    />

                    {imagenActual && !archivo && (
                        <Controller
                            name="quitarImagen"
                            control={control}
                            render={({ field }) => (
                                <label className="flex items-center gap-2 text-sm">
                                    <Checkbox
                                        checked={field.value}
                                        onCheckedChange={(checked) => field.onChange(checked === true)}
                                    />
                                    Quitar la imagen actual
                                </label>
                            )}
                        />
                    )}
                </FieldGroup>
            </div>

            {errors.root && (
                <p className="rounded-md bg-destructive/10 px-3 py-2 text-sm text-destructive">
                    {errors.root.message}
                </p>
            )}

            {/* Pie fijo: los botones siempre visibles aunque haya scroll */}
            <div className="sticky -bottom-6 -mx-6 -mb-6 flex justify-end gap-2 border-t bg-background px-6 py-4">
                <Button type="button" variant="outline" onClick={onCancel} disabled={isSubmitting}>
                    Cancelar
                </Button>
                <Button type="submit" disabled={isSubmitting}>
                    {isSubmitting && <Loader2 className="animate-spin" />}
                    {isSubmitting ? "Guardando..." : submitLabel}
                </Button>
            </div>
        </form>
    )
}
