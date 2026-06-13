namespace SIGEBI.Domain.Exceptions;

// Se lanza al intentar prestar un ejemplar que no está disponible.
public class LibroNoDisponibleException : DomainException
{
    public string CodigoEjemplar { get; }

    public LibroNoDisponibleException(string codigoEjemplar, string mensaje)
        : base(mensaje)
    {
        CodigoEjemplar = codigoEjemplar;
    }

    public LibroNoDisponibleException(string codigoEjemplar, string mensaje,
                                      Exception excepcionInterna)
        : base(mensaje, excepcionInterna)
    {
        CodigoEjemplar = codigoEjemplar;
    }
}
