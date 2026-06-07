namespace SIGEBI.Domain.Exceptions;

/// <summary>
/// Excepción lanzada cuando se intenta prestar un ejemplar
/// que no está en estado disponible.
/// </summary>
public class LibroNoDisponibleException : DomainException
{
    /// <summary>Código de inventario del ejemplar no disponible.</summary>
    public string CodigoEjemplar { get; }

    /// <summary>
    /// Crea una instancia indicando qué ejemplar no está disponible.
    /// </summary>
    /// <param name="codigoEjemplar">Código de inventario del ejemplar.</param>
    /// <param name="mensaje">Descripción del estado del ejemplar.</param>
    public LibroNoDisponibleException(string codigoEjemplar, string mensaje)
        : base(mensaje)
    {
        CodigoEjemplar = codigoEjemplar;
    }

    /// <summary>
    /// Crea una instancia con código de ejemplar, mensaje y excepción interna.
    /// </summary>
    public LibroNoDisponibleException(string codigoEjemplar, string mensaje,
                                      Exception excepcionInterna)
        : base(mensaje, excepcionInterna)
    {
        CodigoEjemplar = codigoEjemplar;
    }
}
