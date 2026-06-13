namespace SIGEBI.Domain.Exceptions;

// Se lanza cuando un usuario con una penalización activa intenta pedir un préstamo.
public class PenalizacionActivaException : DomainException
{
    public int UsuarioId { get; }

    public PenalizacionActivaException(int usuarioId, string mensaje)
        : base(mensaje)
    {
        UsuarioId = usuarioId;
    }

    public PenalizacionActivaException(int usuarioId, string mensaje,
                                       Exception excepcionInterna)
        : base(mensaje, excepcionInterna)
    {
        UsuarioId = usuarioId;
    }
}
