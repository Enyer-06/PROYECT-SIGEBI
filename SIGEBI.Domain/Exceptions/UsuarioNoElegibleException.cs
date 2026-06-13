namespace SIGEBI.Domain.Exceptions;

// Se lanza cuando el usuario no cumple los requisitos para un préstamo
// (cuenta inactiva o límite de préstamos alcanzado).
public class UsuarioNoElegibleException : DomainException
{
    public int UsuarioId { get; }

    public UsuarioNoElegibleException(int usuarioId, string mensaje)
        : base(mensaje)
    {
        UsuarioId = usuarioId;
    }

    public UsuarioNoElegibleException(int usuarioId, string mensaje, Exception excepcionInterna)
        : base(mensaje, excepcionInterna)
    {
        UsuarioId = usuarioId;
    }
}
