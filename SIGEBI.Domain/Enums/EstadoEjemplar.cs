namespace SIGEBI.Domain.Enums;

/// <summary>
/// Representa los posibles estados físicos de un ejemplar de libro.
/// </summary>
public enum EstadoEjemplar
{
    /// <summary>El ejemplar está disponible para ser prestado.</summary>
    Disponible = 1,

    /// <summary>El ejemplar se encuentra actualmente prestado a un usuario.</summary>
    Prestado = 2,

    /// <summary>El ejemplar está en proceso de reparación o mantenimiento.</summary>
    EnMantenimiento = 3,

    /// <summary>El ejemplar ha sido dado de baja por daño irreparable o pérdida.</summary>
    DadoDeBaja = 4
}
