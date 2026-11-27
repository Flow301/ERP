import { useState } from "react"
import { useSearchParams } from "react-router"
import { UserPlus } from "lucide-react"
import { toast } from "sonner"
import { Button } from "@/components/ui/button"
import ConfirmDialog from "@/components/shared/ConfirmDialog"
import EstadoError from "@/components/shared/EstadoError"
import EstadoVacio from "@/components/shared/EstadoVacio"
import { useAuth } from "@/hooks/useAuth"
import { useRoles } from "@/hooks/useRoles"
import { useUsuarios } from "@/hooks/useUsuarios"
import { usuarioService } from "@/services/usuarioService"
import { getUserMessage } from "@/utils/apiError"
import UsuarioFormDialog from "@/features/usuarios/components/UsuarioFormDialog"
import UsuariosFiltros from "@/features/usuarios/components/UsuariosFiltros"
import UsuariosTabla from "@/features/usuarios/components/UsuariosTabla"

// Página CONTENEDORA del módulo de Usuarios: mismo patrón que ProductosPage.
// La API devuelve todos los usuarios (son pocos), así que la búsqueda y los
// filtros se aplican aquí, en el cliente; igual se guardan en la URL.
export default function UsuariosPage() {
  const { user } = useAuth()
  const [searchParams, setSearchParams] = useSearchParams()

  const filtros = {
    search: searchParams.get("search") ?? "",
    role: searchParams.get("role") ?? "",
    status: searchParams.get("status") ?? "",
  }

  const { usuarios, loading, error, reload } = useUsuarios()
  const { roles } = useRoles()

  // Estado local de la pantalla
  const [formulario, setFormulario] = useState(null) // null | { usuario: null | fila }
  const [aCambiar, setACambiar] = useState(null) // usuario al que se le cambia el estado
  const [cambiando, setCambiando] = useState(false)

  function actualizarFiltros(cambios) {
    const siguiente = new URLSearchParams(searchParams)
    for (const [clave, valor] of Object.entries(cambios)) {
      if (valor === "" || valor == null) siguiente.delete(clave)
      else siguiente.set(clave, String(valor))
    }
    setSearchParams(siguiente)
  }

  // Filtro en el cliente: se calcula en cada render, no se guarda en estado.
  const texto = filtros.search.toLowerCase()
  const visibles = (usuarios ?? []).filter(
    (u) =>
      (!texto ||
        [u.login, u.fullName, u.email].some((campo) => campo?.toLowerCase().includes(texto))) &&
      (!filtros.role || u.roleName === filtros.role) &&
      (!filtros.status || String(u.status) === filtros.status)
  )

  function alGuardar() {
    setFormulario(null)
    reload()
  }

  async function confirmarCambioEstado() {
    const nuevoEstado = !aCambiar.status
    setCambiando(true)
    try {
      // PUT /api/User/{id} con los datos de la fila y el estado nuevo.
      await usuarioService.changeStatus(aCambiar, nuevoEstado)
      toast.success(`Usuario «${aCambiar.login}» ${nuevoEstado ? "activado" : "desactivado"}.`)
      reload()
    } catch (err) {
      toast.error(getUserMessage(err))
    } finally {
      setCambiando(false)
      setACambiar(null)
    }
  }

  const desactivando = aCambiar?.status === true

  return (
    <div className="grid gap-6">
      <div className="flex flex-wrap items-end justify-between gap-4">
        <div>
          <h1 className="text-2xl font-semibold tracking-tight">Usuarios</h1>
          <p className="text-muted-foreground">Administración de usuarios y roles.</p>
        </div>
        <Button onClick={() => setFormulario({ usuario: null })}>
          <UserPlus />
          Nuevo usuario
        </Button>
      </div>

      <UsuariosFiltros
        filtros={filtros}
        roles={roles}
        onChange={actualizarFiltros}
        onClear={() => setSearchParams({})}
      />

      {error ? (
        <EstadoError error={error} onRetry={reload} />
      ) : !loading && visibles.length === 0 ? (
        <EstadoVacio mensaje="No se encontraron usuarios con los filtros aplicados.">
          <Button variant="outline" size="sm" onClick={() => setSearchParams({})}>
            Limpiar filtros
          </Button>
        </EstadoVacio>
      ) : (
        <>
          <UsuariosTabla
            usuarios={visibles}
            loading={loading}
            idUsuarioActual={user.idUser}
            onEditar={(usuario) => setFormulario({ usuario })}
            onCambiarEstado={setACambiar}
          />
          {!loading && (
            <p className="text-sm text-muted-foreground">
              {visibles.length} de {usuarios.length} usuarios
            </p>
          )}
        </>
      )}

      {formulario && (
        <UsuarioFormDialog
          key={formulario.usuario?.idUser ?? "nuevo"}
          usuario={formulario.usuario}
          onClose={() => setFormulario(null)}
          onSaved={alGuardar}
        />
      )}

      <ConfirmDialog
        open={aCambiar !== null}
        title={desactivando ? "¿Desactivar este usuario?" : "¿Activar este usuario?"}
        description={
          desactivando
            ? `«${aCambiar?.login}» no podrá iniciar sesión. Su historial (por ejemplo, facturas) se conserva.`
            : `«${aCambiar?.login}» podrá volver a iniciar sesión con su contraseña actual.`
        }
        confirmText={desactivando ? "Desactivar" : "Activar"}
        destructive={desactivando}
        loading={cambiando}
        onConfirm={confirmarCambioEstado}
        onCancel={() => setACambiar(null)}
      />
    </div>
  )
}

