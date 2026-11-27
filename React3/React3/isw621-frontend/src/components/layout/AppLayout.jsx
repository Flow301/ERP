import { NavLink, Outlet } from "react-router"
import { House, LogOut, Package, UserRound, Users } from "lucide-react"
import { Badge } from "@/components/ui/badge"
import { Button } from "@/components/ui/button"
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuLabel,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from "@/components/ui/dropdown-menu"
import { useAuth } from "@/hooks/useAuth"
import { cn } from "@/lib/utils"
import { ROLES, ROLES_PRODUCTOS } from "@/utils/roles"

// Menú dinámico: cada opción indica qué roles la ven.
// Sin "roles", la ve cualquier usuario autenticado.
// Ocultar una opción NO protege la ruta: eso lo hacen RoleRoute y la API.
const menu = [
  { to: "/", label: "Inicio", icon: House, end: true },
  { to: "/productos", label: "Productos", icon: Package, roles: ROLES_PRODUCTOS },
  { to: "/usuarios", label: "Usuarios", icon: Users, roles: [ROLES.ADMINISTRADOR] },
]

export default function AppLayout() {
  const { user, hasRole, logout } = useAuth()

  const opciones = menu.filter((opcion) => !opcion.roles || hasRole(...opcion.roles))

  return (
    <div className="flex min-h-svh flex-col bg-muted/40">
      <header className="sticky top-0 z-10 border-b bg-background">
        <div className="mx-auto flex h-14 max-w-6xl items-center gap-6 px-4">
          <span className="font-semibold">ISW-621 · Admin</span>

          <nav className="flex flex-1 items-center gap-1">
            {opciones.map(({ to, label, icon: Icon, end }) => (
              <NavLink
                key={to}
                to={to}
                end={end}
                className={({ isActive }) =>
                  cn(
                    "flex items-center gap-2 rounded-md px-3 py-2 text-sm text-muted-foreground transition-colors hover:bg-accent hover:text-accent-foreground",
                    isActive && "bg-accent font-medium text-accent-foreground"
                  )
                }
              >
                <Icon className="size-4" />
                <span className="hidden sm:inline">{label}</span>
              </NavLink>
            ))}
          </nav>

          <DropdownMenu>
            <DropdownMenuTrigger asChild>
              <Button variant="ghost" size="sm" aria-label="Menú de usuario">
                <UserRound />
                <span className="hidden max-w-40 truncate sm:inline">{user.fullName}</span>
              </Button>
            </DropdownMenuTrigger>
            <DropdownMenuContent align="end" className="w-56">
              <DropdownMenuLabel className="grid gap-1">
                <span className="truncate">{user.fullName}</span>
                <span className="text-xs font-normal text-muted-foreground">{user.login}</span>
                <Badge variant="secondary" className="w-fit">
                  {user.role}
                </Badge>
              </DropdownMenuLabel>
              <DropdownMenuSeparator />
              <DropdownMenuItem onSelect={() => logout()}>
                <LogOut />
                Cerrar sesión
              </DropdownMenuItem>
            </DropdownMenuContent>
          </DropdownMenu>
        </div>
      </header>

      <main className="mx-auto w-full max-w-6xl flex-1 p-4 md:p-6">
        <Outlet />
      </main>
    </div>
  )
}
