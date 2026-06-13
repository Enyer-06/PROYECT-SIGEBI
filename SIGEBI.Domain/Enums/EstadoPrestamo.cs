namespace SIGEBI.Domain.Enums;

// Estados del ciclo de vida de un préstamo.
public enum EstadoPrestamo
{
    Activo = 1,
    DevueltoATiempo = 2,
    DevueltoConRetraso = 3,
    Vencido = 4,
    Cancelado = 5
}
