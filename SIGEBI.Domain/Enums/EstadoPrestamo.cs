namespace SIGEBI.Domain.Enums;

/// <summary>
/// Representa los posibles estados del ciclo de vida de un préstamo.
/// </summary>
public enum EstadoPrestamo
{
    /// <summary>El préstamo está vigente dentro del plazo establecido.</summary>
    Activo = 1,

    /// <summary>El libro fue devuelto antes o en la fecha límite.</summary>
    DevueltoATiempo = 2,

    /// <summary>El libro fue devuelto pero con retraso.</summary>
    DevueltoConRetraso = 3,

    /// <summary>El plazo de devolución ha vencido y el libro no ha sido devuelto.</summary>
    Vencido = 4,

    /// <summary>El préstamo fue cancelado antes de que el usuario recogiera el libro.</summary>
    Cancelado = 5
}
