using SIGEBI.Domain.Entities.Biblioteca;
using SIGEBI.Domain.Entities.Usuarios;
using SIGEBI.Domain.Enums;

namespace SIGEBI.Domain.Entities.Prestamos;

// Préstamo de un ejemplar a un usuario. Controla las fechas y el estado del préstamo.
public class Prestamo
{
    public int Id { get; private set; }
    public int UsuarioId { get; private set; }
    public Usuario? Usuario { get; private set; }
    public int EjemplarId { get; private set; }
    public Ejemplar? Ejemplar { get; private set; }
    public DateTime FechaInicio { get; private set; }
    public DateTime FechaLimite { get; private set; }
    public DateTime? FechaDevolucion { get; private set; }
    public EstadoPrestamo Estado { get; private set; }
    public int BibliotecarioId { get; private set; }
    public string Notas { get; private set; } = string.Empty;

    // Requerido por EF Core.
    private Prestamo() { }

    public Prestamo(int usuarioId, int ejemplarId, int diasPrestamo, int bibliotecarioId)
    {
        if (diasPrestamo < 1)
            throw new ArgumentOutOfRangeException(
                nameof(diasPrestamo), "Los días de préstamo deben ser al menos 1.");

        UsuarioId = usuarioId;
        EjemplarId = ejemplarId;
        BibliotecarioId = bibliotecarioId;
        FechaInicio = DateTime.UtcNow;
        FechaLimite = FechaInicio.AddDays(diasPrestamo);
        Estado = EstadoPrestamo.Activo;
    }

    // Registra la devolución y marca si fue a tiempo o con retraso.
    public void RegistrarDevolucion(DateTime fechaDevolucion)
    {
        if (Estado == EstadoPrestamo.Cancelado)
            throw new InvalidOperationException(
                $"El préstamo #{Id} fue cancelado y no puede registrar devolución.");

        if (FechaDevolucion.HasValue)
            throw new InvalidOperationException(
                $"El préstamo #{Id} ya tiene una devolución registrada el {FechaDevolucion:dd/MM/yyyy}.");

        FechaDevolucion = fechaDevolucion;

        Estado = fechaDevolucion.Date <= FechaLimite.Date
            ? EstadoPrestamo.DevueltoATiempo
            : EstadoPrestamo.DevueltoConRetraso;
    }

    // Marca el préstamo como vencido si ya pasó la fecha límite sin devolverse.
    public void VerificarVencimiento()
    {
        if (Estado == EstadoPrestamo.Activo && DateTime.UtcNow.Date > FechaLimite.Date)
            Estado = EstadoPrestamo.Vencido;
    }

    // Solo se puede cancelar mientras el préstamo sigue activo.
    public void Cancelar()
    {
        if (Estado != EstadoPrestamo.Activo)
            throw new InvalidOperationException(
                $"Solo se pueden cancelar préstamos activos. Estado actual: {Estado}.");

        Estado = EstadoPrestamo.Cancelado;
    }

    public bool TieneRetraso()
        => Estado == EstadoPrestamo.Vencido || Estado == EstadoPrestamo.DevueltoConRetraso;

    // Días de retraso. Si ya se devolvió usa la fecha real; si no, la fecha actual.
    public int ObtenerDiasRetraso()
    {
        var fechaReferencia = FechaDevolucion ?? DateTime.UtcNow;
        var diferencia = (fechaReferencia.Date - FechaLimite.Date).Days;
        return diferencia > 0 ? diferencia : 0;
    }

    public void AgregarNotas(string notas)
        => Notas = notas?.Trim() ?? string.Empty;

    public override string ToString()
        => $"Préstamo #{Id} | Usuario: {UsuarioId} | Ejemplar: {EjemplarId} | " +
           $"Límite: {FechaLimite:dd/MM/yyyy} | Estado: {Estado}";
}
