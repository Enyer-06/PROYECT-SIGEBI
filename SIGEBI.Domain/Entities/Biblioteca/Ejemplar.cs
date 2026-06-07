using SIGEBI.Domain.Enums;
using SIGEBI.Domain.Exceptions;

namespace SIGEBI.Domain.Entities.Biblioteca;

/// <summary>
/// Representa un ejemplar físico de un libro.
/// Contiene la lógica de disponibilidad y controla los cambios de estado.
/// </summary>
public class Ejemplar
{
    // ─────────────────────────────────────────
    //  Propiedades
    // ─────────────────────────────────────────

    /// <summary>Identificador único del ejemplar.</summary>
    public int Id { get; private set; }

    /// <summary>Código interno de inventario del ejemplar (ej: BIB-001-A).</summary>
    public string CodigoInventario { get; private set; } = string.Empty;

    /// <summary>Identificador del libro al que pertenece este ejemplar.</summary>
    public int LibroId { get; private set; }

    /// <summary>Referencia al libro al que pertenece este ejemplar.</summary>
    public Libro? Libro { get; private set; }

    /// <summary>Estado actual del ejemplar dentro del ciclo de vida.</summary>
    public EstadoEjemplar Estado { get; private set; }

    /// <summary>Fecha en que el ejemplar fue dado de alta en el sistema.</summary>
    public DateTime FechaIngreso { get; private set; }

    /// <summary>Observaciones adicionales sobre el estado físico del ejemplar.</summary>
    public string Observaciones { get; private set; } = string.Empty;

    // ─────────────────────────────────────────
    //  Constructores
    // ─────────────────────────────────────────

    /// <summary>Constructor requerido por frameworks ORM.</summary>
    private Ejemplar() { }

    /// <summary>
    /// Crea un nuevo ejemplar para un libro dado.
    /// </summary>
    /// <param name="codigoInventario">Código único de inventario.</param>
    /// <param name="libroId">Identificador del libro al que pertenece.</param>
    /// <exception cref="ArgumentException">Si el código de inventario está vacío.</exception>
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

    // ─────────────────────────────────────────
    //  Lógica de disponibilidad
    // ─────────────────────────────────────────

    /// <summary>
    /// Determina si el ejemplar puede ser prestado actualmente.
    /// </summary>
    /// <returns><c>true</c> si el estado es <see cref="EstadoEjemplar.Disponible"/>.</returns>
    public bool EstaDisponible()
        => Estado == EstadoEjemplar.Disponible;

    /// <summary>
    /// Registra que el ejemplar ha sido prestado a un usuario.
    /// Cambia el estado a <see cref="EstadoEjemplar.Prestado"/>.
    /// </summary>
    /// <exception cref="LibroNoDisponibleException">
    /// Si el ejemplar no está en estado Disponible.
    /// </exception>
    public void Prestar()
    {
        if (!EstaDisponible())
            throw new LibroNoDisponibleException(
                CodigoInventario, $"El ejemplar '{CodigoInventario}' no está disponible. " +
                $"Estado actual: {Estado}.");

        Estado = EstadoEjemplar.Prestado;
    }

    /// <summary>
    /// Registra la devolución del ejemplar y lo marca como disponible nuevamente.
    /// </summary>
    /// <exception cref="InvalidOperationException">
    /// Si el ejemplar no estaba en estado Prestado.
    /// </exception>
    public void Devolver()
    {
        if (Estado != EstadoEjemplar.Prestado)
            throw new InvalidOperationException(
                $"No se puede devolver el ejemplar '{CodigoInventario}' " +
                $"porque su estado actual es '{Estado}', no 'Prestado'.");

        Estado = EstadoEjemplar.Disponible;
    }

    /// <summary>
    /// Envía el ejemplar a mantenimiento o reparación.
    /// </summary>
    public void EnviarAMantenimiento()
    {
        if (Estado == EstadoEjemplar.DadoDeBaja)
            throw new InvalidOperationException(
                $"El ejemplar '{CodigoInventario}' ha sido dado de baja y no puede enviarse a mantenimiento.");

        Estado = EstadoEjemplar.EnMantenimiento;
    }

    /// <summary>
    /// Da de baja el ejemplar de forma permanente (pérdida o daño irreparable).
    /// </summary>
    public void DarDeBaja(string motivo)
    {
        if (Estado == EstadoEjemplar.Prestado)
            throw new InvalidOperationException(
                $"No se puede dar de baja el ejemplar '{CodigoInventario}' mientras está prestado.");

        Estado = EstadoEjemplar.DadoDeBaja;
        Observaciones = string.IsNullOrWhiteSpace(motivo) ? "Dado de baja." : motivo.Trim();
    }

    /// <summary>
    /// Agrega o actualiza las observaciones del ejemplar.
    /// </summary>
    /// <param name="observaciones">Texto descriptivo del estado físico.</param>
    public void ActualizarObservaciones(string observaciones)
        => Observaciones = observaciones?.Trim() ?? string.Empty;

    /// <inheritdoc/>
    public override string ToString()
        => $"Ejemplar [{CodigoInventario}] — Estado: {Estado}";
}
