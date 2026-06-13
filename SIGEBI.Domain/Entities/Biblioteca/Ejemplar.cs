using SIGEBI.Domain.Enums;
using SIGEBI.Domain.Exceptions;

namespace SIGEBI.Domain.Entities.Biblioteca;

// Ejemplar físico de un libro. Maneja su disponibilidad y los cambios de estado.
public class Ejemplar
{
    public int Id { get; private set; }
    public string CodigoInventario { get; private set; } = string.Empty;
    public int LibroId { get; private set; }
    public Libro? Libro { get; private set; }
    public EstadoEjemplar Estado { get; private set; }
    public DateTime FechaIngreso { get; private set; }
    public string Observaciones { get; private set; } = string.Empty;

    // Requerido por EF Core.
    private Ejemplar() { }

    public Ejemplar(string codigoInventario, int libroId)
    {
        if (string.IsNullOrWhiteSpace(codigoInventario))
            throw new ArgumentException(
                "El código de inventario no puede estar vacío.", nameof(codigoInventario));

        CodigoInventario = codigoInventario.Trim().ToUpperInvariant();
        LibroId = libroId;
        Estado = EstadoEjemplar.Disponible;
        FechaIngreso = DateTime.UtcNow;
    }

    public bool EstaDisponible()
        => Estado == EstadoEjemplar.Disponible;

    public void Prestar()
    {
        if (!EstaDisponible())
            throw new LibroNoDisponibleException(
                CodigoInventario, $"El ejemplar '{CodigoInventario}' no está disponible. " +
                $"Estado actual: {Estado}.");

        Estado = EstadoEjemplar.Prestado;
    }

    public void Devolver()
    {
        if (Estado != EstadoEjemplar.Prestado)
            throw new InvalidOperationException(
                $"No se puede devolver el ejemplar '{CodigoInventario}' " +
                $"porque su estado actual es '{Estado}', no 'Prestado'.");

        Estado = EstadoEjemplar.Disponible;
    }

    public void EnviarAMantenimiento()
    {
        if (Estado == EstadoEjemplar.DadoDeBaja)
            throw new InvalidOperationException(
                $"El ejemplar '{CodigoInventario}' ha sido dado de baja y no puede enviarse a mantenimiento.");

        Estado = EstadoEjemplar.EnMantenimiento;
    }

    public void DarDeBaja(string motivo)
    {
        if (Estado == EstadoEjemplar.Prestado)
            throw new InvalidOperationException(
                $"No se puede dar de baja el ejemplar '{CodigoInventario}' mientras está prestado.");

        Estado = EstadoEjemplar.DadoDeBaja;
        Observaciones = string.IsNullOrWhiteSpace(motivo) ? "Dado de baja." : motivo.Trim();
    }

    public void ActualizarObservaciones(string observaciones)
        => Observaciones = observaciones?.Trim() ?? string.Empty;

    public override string ToString()
        => $"Ejemplar [{CodigoInventario}] — Estado: {Estado}";
}
