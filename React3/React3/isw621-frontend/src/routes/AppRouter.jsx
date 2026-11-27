import { createBrowserRouter } from "react-router"
import AppLayout from "@/components/layout/AppLayout"
import NotFound from "@/components/shared/NotFound"
import HomePage from "@/features/home/pages/HomePage"
import LoginPage from "@/features/auth/pages/LoginPage"
import SinPermisosPage from "@/features/auth/pages/SinPermisosPage"
import ProductosPage from "@/features/productos/pages/ProductosPage"
import ProductoDetallePage from "@/features/productos/pages/ProductoDetallePage"
import UsuariosPage from "@/features/usuarios/pages/UsuariosPage"
import ProtectedRoute from "@/routes/ProtectedRoute"
import RoleRoute from "@/routes/RoleRoute"
import RootLayout from "@/routes/RootLayout"
import { ROLES, ROLES_PRODUCTOS } from "@/utils/roles"

// Definición central de rutas.
//   RootLayout (AuthProvider)
//   ├─ /login                      pública
//   ├─ ProtectedRoute              exige sesión
//   │   └─ AppLayout (menú)
//   │       ├─ /, /sin-permisos              cualquier rol
//   │       ├─ RoleRoute Administrador, Vendedor
//   │       │   └─ /productos, /productos/:id
//   │       └─ RoleRoute Administrador
//   │           └─ /usuarios
//   └─ *                           404
export const router = createBrowserRouter([
  {
    element: <RootLayout />,
    children: [
      { path: "/login", element: <LoginPage /> },
      {
        element: <ProtectedRoute />,
        children: [
          {
            path: "/",
            element: <AppLayout />,
            children: [
              { index: true, element: <HomePage /> },
              { path: "sin-permisos", element: <SinPermisosPage /> },
              {
                element: <RoleRoute roles={ROLES_PRODUCTOS} />,
                children: [
                  { path: "productos", element: <ProductosPage /> },
                  { path: "productos/:id", element: <ProductoDetallePage /> },
                ],
              },
              {
                element: <RoleRoute roles={[ROLES.ADMINISTRADOR]} />,
                children: [{ path: "usuarios", element: <UsuariosPage /> }],
              },
            ],
          },
        ],
      },
      { path: "*", element: <NotFound /> },
    ],
  },
])
