namespace SIGEBI.Domain.Entities.Prestamos;

/// <summary>
/// Registra el evento de devolución de un ejemplar y encapsula
/// la lógica para detectar entregas tardías y calcular días de retraso.
/// </summary>
public class Devolucion
{
    // ─────────────────────────────────────────
    //  Propiedades
    // ─────────────────────────────────────────

    /// <summary>Identificador único del registro de devolución.</summary>
    public int Id { get; private set; }

    /// <summary>Identificador del préstamo al que corresponde esta devolución.</summary>
    public int PrestamoId { get; private set; }

    /// <summary>Referencia al préstamo devuelto.</summary>
    public Prestamo? Prestamo { get; private set; }

    /// <summary>Fecha y hora en que se realizó la devolución efectiva.</summary>
    public DateTime FechaDevolucion { get; private set; }

    /// <summary>Fecha límite que tenía el préstamo para ser devuelto sin penalización.</summary>
    public DateTime FechaLimitePrestamo { get; private set; }

    /// <summary>Número de días de retraso calculados al registrar la devolución.</summary>
    public int DiasRetraso { get; private set; }

    /// <summary>Indica si la devolución fue tardía respecto a la fecha límite.</summary>
    public bool EsTardia { get; private set; }

    /// <summary>Condición física del ejemplar al momento de la devolución.</summary>
    public string CondicionEjemplar { get; private set; } = string.Empty;

    /// <summary>Identificador del bibliotecario que recibió el ejemplar.</summary>
    public int BibliotecarioId { get; private set; }

    // ─────────────────────────────────────────
    //  Constructores
    // ─────────────────────────────────────────

    /// <summary>Constructor requerido por frameworks ORM.</summary>
    private Devolucion() { }

    /// <summary>
    /// Registra una devolución y calcula automáticamente los días de retraso.
    /// </summary>
    /// <param name="prestamoId">ID del préstamo que se devuelve.</param>
    /// <param name="fechaLimitePrestamo">Fecha límite original del préstamo.</param>
    /// <param name="condicionEjemplar">Descripción del estado físico del libro.</param>
    /// <param name="bibliotecarioId">ID del bibliotecario que recibe el libro.</param>
    /// <exception cref="ArgumentException">Si la condición del ejemplar está vacía.</exception>
    public Devolucion(int prestamoId, DateTime fechaLimitePrestamo,
                      string condicionEjemplar, int bibliotecarioId)
    {
        if (string.IsNullOrWhiteSpace(condicionEjemplar))
            throw new ArgumentException(
                "La condición del ejemplar es obligatoria al registrar una devolución.",
                nameof(condicionEjemplar));

        PrestamoId = prestamoId;
        FechaLimitePrestamo = fechaLimitePrestamo;
        FechaDevolucion = DateTime.UtcNow;
        BibliotecarioId = bibliotecarioId;
        CondicionEjemplar = condicionEjemplar.Trim();

        CalcularRetraso();
    }

    // ─────────────────────────────────────────
    //  Lógica de retraso
    // ─────────────────────────────────────────

    /// <summary>
    /// Determina si la devolución es tardía comparando la fecha de devolución
    /// con la fecha límite del préstamo.
    /// </summary>
    /// <returns><c>true</c> si el libro fue devuelto después de la fecha límite.</returns>
    public bool DetectarEntregaTardia()
        => FechaDevolucion.Date > FechaLimitePrestamo.Date;

    /// <summary>
    /// Calcula la cantidad de días de retraso entre la fecha límite y la fecha real de devolución.
    /// </summary>
    /// <returns>
    /// Número de días de retraso. Retorna 0 si la devolución fue a tiempo.
    /// </returns>
    public int CalcularDiasRetraso()
    {
        var diferencia = (FechaDevolucion.Date - FechaLimitePrestamo.Date).Days;
        return diferencia > 0 ? diferencia : 0;
    }

    // ─────────────────────────────────────────
    //  Métodos privados
    // ─────────────────────────────────────────

    private void CalcularRetraso()
    {
        EsTardia = DetectarEntregaTardia();
        DiasRetraso = CalcularDiasRetraso();
    }

    /// <inheritdoc/>
    public override string ToString()
        => $"Devolución #{Id} | Préstamo: {PrestamoId} | " +
           $"Fecha: {FechaDevolucion:dd/MM/yyyy} | " +
           $"Tardía: {(EsTardia ? $"Sí ({DiasRetraso} días)" : "No")}";
}
