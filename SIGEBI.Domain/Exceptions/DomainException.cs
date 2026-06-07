namespace SIGEBI.Domain.Exceptions;

/// <summary>
/// Clase base para todas las excepciones del dominio SIGEBI.
/// Permite distinguir errores de lógica de negocio de errores técnicos
/// en las capas superiores de la aplicación.
/// </summary>
public abstract class DomainException : Exception
{
    /// <summary>
    /// Crea una excepción de dominio con un mensaje descriptivo.
    /// </summary>
    /// <param name="mensaje">Mensaje legible para el desarrollador o usuario.</param>
    protected DomainException(string mensaje)
        : base(mensaje) { }

    /// <summary>
    /// Crea una excepción de dominio con mensaje y excepción interna.
    /// </summary>
    /// <param name="mensaje">Mensaje descriptivo.</param>
    /// <param name="excepcionInterna">Excepción original que causó el error.</param>
    protected DomainException(string mensaje, Exception excepcionInterna)
        : base(mensaje, excepcionInterna) { }
}
