namespace SIGEBI.Domain.Entities.Prestamos;

// Registro de la devolución de un ejemplar. Calcula si la entrega fue tardía.
public class Devolucion
{
    public int Id { get; private set; }
    public int PrestamoId { get; private set; }
    public Prestamo? Prestamo { get; private set; }
    public DateTime FechaDevolucion { get; private set; }
    public DateTime FechaLimitePrestamo { get; private set; }
    public int DiasRetraso { get; private set; }
    public bool EsTardia { get; private set; }
    public string CondicionEjemplar { get; private set; } = string.Empty;
    public int BibliotecarioId { get; private set; }

    // Requerido por EF Core.
    private Devolucion() { }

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

    public bool DetectarEntregaTardia()
        => FechaDevolucion.Date > FechaLimitePrestamo.Date;

    public int CalcularDiasRetraso()
    {
        var diferencia = (FechaDevolucion.Date - FechaLimitePrestamo.Date).Days;
        return diferencia > 0 ? diferencia : 0;
    }

    private void CalcularRetraso()
    {
        EsTardia = DetectarEntregaTardia();
        DiasRetraso = CalcularDiasRetraso();
    }

    public override string ToString()
        => $"Devolución #{Id} | Préstamo: {PrestamoId} | " +
           $"Fecha: {FechaDevolucion:dd/MM/yyyy} | " +
           $"Tardía: {(EsTardia ? $"Sí ({DiasRetraso} días)" : "No")}";
}
