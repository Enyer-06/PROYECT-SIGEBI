namespace SIGEBI.Domain.Exceptions;

/// <summary>
/// Excepción lanzada cuando un usuario intenta realizar un préstamo
/// pero no cumple los criterios de elegibilidad del sistema.
/// Casos: cuenta inactiva, límite de préstamos alcanzado.
/// </summary>
public class UsuarioNoElegibleException : DomainException
{
    /// <summary>Identificador del usuario que no es elegible.</summary>
    public int UsuarioId { get; }

    /// <summary>
    /// Crea una nueva instancia de la excepción con el ID del usuario y el motivo.
    /// </summary>
    /// <param name="usuarioId">ID del usuario rechazado.</param>
    /// <param name="mensaje">Descripción del motivo por el que no es elegible.</param>
    public UsuarioNoElegibleException(int usuarioId, string mensaje)
        : base(mensaje)
    {
        UsuarioId = usuarioId;
    }

    /// <summary>
    /// Crea una instancia con ID de usuario, mensaje y excepción interna.
    /// </summary>
    public UsuarioNoElegibleException(int usuarioId, string mensaje, Exception excepcionInterna)
        : base(mensaje, excepcionInterna)
    {
        UsuarioId = usuarioId;
    }
}
