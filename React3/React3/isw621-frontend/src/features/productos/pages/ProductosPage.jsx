import { useState } from "react"
import { useSearchParams } from "react-router"
import { Plus } from "lucide-react"
import { toast } from "sonner"
import { Button } from "@/components/ui/button"
import ConfirmDialog from "@/components/shared/ConfirmDialog"
import EstadoError from "@/components/shared/EstadoError"
import EstadoVacio from "@/components/shared/EstadoVacio"
import Paginacion from "@/components/shared/Paginacion"
import { useProductos } from "@/hooks/useProductos"
import ProductosFiltros from "@/features/productos/components/ProductosFiltros"
import ProductosTabla from "@/features/productos/components/ProductosTabla"
import ProductoFormDialog from "@/features/productos/components/ProductoFormDialog"
import { productoService } from "@/services/productoService"
import { getUserMessage } from "@/utils/apiError"
import { useAuth } from "@/hooks/useAuth"
import { ROLES } from "@/utils/roles"

const PAGE_SIZE = 10

// Componente contenedor: lee los filtros de la URL, pide los datos
// con el hook, decide qué estado de la UI mostrar y coordina el CRUD:
// abre el formulario, confirma la desactivación y refresca el listado.
export default function ProductosPage() {
  // La URL es la "fuente de verdad" de los filtros:
  // /productos?search=camisa&status=false&sortBy=price&sortDirection=desc&page=2
  const [searchParams, setSearchParams] = useSearchParams()

  const filtros = {
    search: searchParams.get("search") ?? "",
    status: searchParams.get("status") ?? "",
    sortBy: searchParams.get("sortBy") ?? "name",
    sortDirection: searchParams.get("sortDirection") ?? "asc",
    page: Number(searchParams.get("page") ?? 1),
    pageSize: PAGE_SIZE,
  }

  const { data, loading, error, reload } = useProductos(filtros)
  // Registrar, editar y desactivar requieren las listas de categorías,
  // bodegas y proveedores, que la API solo entrega al Administrador.
  const { hasRole } = useAuth()
  const puedeEditar = hasRole(ROLES.ADMINISTRADOR)


  // Estado LOCAL de la página (no va en la URL):
  //   formulario = null (cerrado) | { productoId: null } (nuevo) | { productoId: 12 } (editar)
  const [formulario, setFormulario] = useState(null)
  const [aEliminar, setAEliminar] = useState(null)
  const [eliminando, setEliminando] = useState(false)

  const abrirNuevo = () => setFormulario({ productoId: null })
  const abrirEditar = (producto) => setFormulario({ productoId: producto.idProduct })
  const cerrarFormulario = () => setFormulario(null)

  // Después de guardar: se cierra el formulario y se vuelve a pedir
  // el listado (refetch) para ver el cambio con los filtros actuales.
  function alGuardar() {
    cerrarFormulario()
    reload()
  }

  async function confirmarEliminar() {
    setEliminando(true)
    try {
      // DELETE /api/Product/{id}: eliminación lógica (Status = false).
      await productoService.remove(aEliminar.idProduct)
      toast.success(`Producto «${aEliminar.productName}» desactivado.`)
      reload()
    } catch (err) {
      toast.error(getUserMessage(err))
      if (err.status === 404) reload() // ya no estaba activo: se actualiza la lista
    } finally {
      setEliminando(false)
      setAEliminar(null)
    }
  }

  // Actualiza solo los parámetros que cambiaron y conserva los demás.
  function actualizarFiltros(cambios) {
    const siguiente = new URLSearchParams(searchParams)

    for (const [clave, valor] of Object.entries(cambios)) {
      if (valor === "" || valor === null || valor === undefined) {
        siguiente.delete(clave)
      } else {
        siguiente.set(clave, String(valor))
      }
    }

    // Si cambió un filtro (y no la página), se vuelve a la página 1.
    if (!("page" in cambios)) siguiente.delete("page")

    setSearchParams(siguiente)
  }

  const limpiarFiltros = () => setSearchParams({})

  const productos = data?.items ?? []

  return (
    <div className="grid gap-6">
      <div className="flex flex-wrap items-end justify-between gap-4">
        <div>
          <h1 className="text-2xl font-semibold tracking-tight">Productos</h1>
          <p className="text-muted-foreground">Mantenimiento del catálogo de productos.</p>
        </div>
        {puedeEditar && (
          <Button onClick={abrirNuevo}>
            <Plus />
            Nuevo producto
          </Button>
        )}

      </div>

      <ProductosFiltros
        filtros={filtros}
        onChange={actualizarFiltros}
        onClear={limpiarFiltros}
      />

      {/* Los cuatro estados de la UI: cargando, error, vacío y con datos */}
      {error ? (
        <EstadoError error={error} onRetry={reload} />
      ) : !loading && productos.length === 0 ? (
        <EstadoVacio mensaje="No se encontraron productos con los filtros aplicados.">
          <Button variant="outline" size="sm" onClick={limpiarFiltros}>
            Limpiar filtros
          </Button>
        </EstadoVacio>
      ) : (
        <>
          <ProductosTabla
            productos={productos}
            loading={loading}
            soloLectura={filtros.status === "false"}
            onEditar={puedeEditar ? abrirEditar : undefined}
            onEliminar={puedeEditar ? setAEliminar : undefined}
          />
          {!loading && (
            <Paginacion
              page={data.page}
              totalPages={data.totalPages}
              totalCount={data.totalCount}
              onPageChange={(page) => actualizarFiltros({ page })}
            />
          )}
        </>
      )}

      {/* Se monta solo mientras está abierto: cada apertura empieza limpia */}
      {formulario && (
        <ProductoFormDialog
          key={formulario.productoId ?? "nuevo"}
          productoId={formulario.productoId}
          onClose={cerrarFormulario}
          onSaved={alGuardar}
        />
      )}

      <ConfirmDialog
        open={aEliminar !== null}
        title="¿Desactivar este producto?"
        description={`«${aEliminar?.productName ?? ""}» dejará de aparecer en el listado de activos. Se conserva en la base de datos y en las facturas.`}
        confirmText="Desactivar"
        loading={eliminando}
        onConfirm={confirmarEliminar}
        onCancel={() => setAEliminar(null)}
      />
    </div>
  )
}
