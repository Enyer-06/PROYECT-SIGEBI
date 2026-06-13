namespace SIGEBI.Domain.Exceptions;

// Base de todas las excepciones de negocio del dominio.
// Sirve para diferenciarlas de los errores técnicos en las capas superiores.
public abstract class DomainException : Exception
{
    protected DomainException(string mensaje)
        : base(mensaje) { }

    protected DomainException(string mensaje, Exception excepcionInterna)
        : base(mensaje, excepcionInterna) { }
}
