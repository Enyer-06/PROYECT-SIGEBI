namespace SIGEBI.Domain.Exceptions;

/// <summary>
/// Excepción lanzada cuando un usuario intenta realizar un préstamo
/// teniendo una penalización activa sin saldar.
/// </summary>
public class PenalizacionActivaException : DomainException
{
    /// <summary>Identificador del usuario con penalización activa.</summary>
    public int UsuarioId { get; }

    /// <summary>
    /// Crea una instancia indicando qué usuario tiene la penalización.
    /// </summary>
    /// <param name="usuarioId">ID del usuario bloqueado.</param>
    /// <param name="mensaje">Descripción de la situación.</param>
    public PenalizacionActivaException(int usuarioId, string mensaje)
        : base(mensaje)
    {
        UsuarioId = usuarioId;
    }

    /// <summary>
    /// Crea una instancia con ID de usuario, mensaje y excepción interna.
    /// </summary>
    public PenalizacionActivaException(int usuarioId, string mensaje,
                                       Exception excepcionInterna)
        : base(mensaje, excepcionInterna)
    {
        UsuarioId = usuarioId;
    }
}
