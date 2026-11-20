import { Loader2 } from "lucide-react"
import {
    AlertDialog,
    AlertDialogAction,
    AlertDialogCancel,
    AlertDialogContent,
    AlertDialogDescription,
    AlertDialogFooter,
    AlertDialogHeader,
    AlertDialogTitle,
} from "@/components/ui/alert-dialog"
import { buttonVariants } from "@/components/ui/button"

// Confirmación reutilizable antes de una acción que no se puede deshacer
// fácilmente. Es de presentación: el padre decide qué pasa al confirmar.
export default function ConfirmDialog({
    open,
    title,
    description,
    confirmText = "Confirmar",
    loading = false,
    onConfirm,
    onCancel,
}) {
    return (
        <AlertDialog open={open} onOpenChange={(abierto) => !abierto && !loading && onCancel()}>
            <AlertDialogContent>
                <AlertDialogHeader>
                    <AlertDialogTitle>{title}</AlertDialogTitle>
                    <AlertDialogDescription>{description}</AlertDialogDescription>
                </AlertDialogHeader>
                <AlertDialogFooter>
                    <AlertDialogCancel disabled={loading}>Cancelar</AlertDialogCancel>
                    <AlertDialogAction
                        className={buttonVariants({ variant: "destructive" })}
                        disabled={loading}
                        onClick={(event) => {
                            // Evita que se cierre solo: se cierra cuando la API responde.
                            event.preventDefault()
                            onConfirm()
                        }}
                    >
                        {loading && <Loader2 className="animate-spin" />}
                        {confirmText}
                    </AlertDialogAction>
                </AlertDialogFooter>
            </AlertDialogContent>
        </AlertDialog>
    )
}
