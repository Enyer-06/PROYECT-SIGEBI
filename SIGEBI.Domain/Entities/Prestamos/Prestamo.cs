using SIGEBI.Domain.Entities.Biblioteca;
using SIGEBI.Domain.Entities.Usuarios;
using SIGEBI.Domain.Enums;

namespace SIGEBI.Domain.Entities.Prestamos;

/// <summary>
/// Representa el contrato de préstamo entre un usuario y la biblioteca.
/// Controla las fechas del ciclo de vida y gestiona transiciones de estado.
/// </summary>
public class Prestamo
{
    // ─────────────────────────────────────────
    //  Propiedades
    // ─────────────────────────────────────────

    /// <summary>Identificador único del préstamo.</summary>
    public int Id { get; private set; }

    /// <summary>Identificador del usuario que solicita el préstamo.</summary>
    public int UsuarioId { get; private set; }

    /// <summary>Referencia al usuario que realizó el préstamo.</summary>
    public Usuario? Usuario { get; private set; }

    /// <summary>Identificador del ejemplar físico prestado.</summary>
    public int EjemplarId { get; private set; }

    /// <summary>Referencia al ejemplar físico prestado.</summary>
    public Ejemplar? Ejemplar { get; private set; }

    /// <summary>Fecha y hora en que se inició el préstamo.</summary>
    public DateTime FechaInicio { get; private set; }

    /// <summary>Fecha límite para la devolución sin penalización.</summary>
    public DateTime FechaLimite { get; private set; }

    /// <summary>Fecha y hora en que se registró la devolución efectiva. Nulo si no ha sido devuelto.</summary>
    public DateTime? FechaDevolucion { get; private set; }

    /// <summary>Estado actual del préstamo en su ciclo de vida.</summary>
    public EstadoPrestamo Estado { get; private set; }

    /// <summary>Identificador del bibliotecario que autorizó el préstamo.</summary>
    public int BibliotecarioId { get; private set; }

    /// <summary>Notas adicionales registradas por el bibliotecario.</summary>
    public string Notas { get; private set; } = string.Empty;

    // ─────────────────────────────────────────
    //  Constructores
    // ─────────────────────────────────────────

    /// <summary>Constructor requerido por frameworks ORM.</summary>
    private Prestamo() { }

    /// <summary>
    /// Crea un nuevo préstamo con las fechas y referencias requeridas.
    /// </summary>
    /// <param name="usuarioId">ID del usuario que realiza el préstamo.</param>
    /// <param name="ejemplarId">ID del ejemplar prestado.</param>
    /// <param name="diasPrestamo">Número de días hábiles permitidos para el préstamo.</param>
    /// <param name="bibliotecarioId">ID del bibliotecario que autoriza el préstamo.</param>
    /// <exception cref="ArgumentOutOfRangeException">Si los días de préstamo son menores a 1.</exception>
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

    // ─────────────────────────────────────────
    //  Control de fechas y estados
    // ─────────────────────────────────────────

    /// <summary>
    /// Registra la devolución del ejemplar y actualiza el estado según si hay retraso.
    /// </summary>
    /// <param name="fechaDevolucion">Fecha en que se recibe físicamente el ejemplar.</param>
    /// <exception cref="InvalidOperationException">Si el préstamo ya fue cerrado o cancelado.</exception>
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

    /// <summary>
    /// Verifica y actualiza el estado a Vencido si la fecha límite fue superada.
    /// </summary>
    public void VerificarVencimiento()
    {
        if (Estado == EstadoPrestamo.Activo && DateTime.UtcNow.Date > FechaLimite.Date)
            Estado = EstadoPrestamo.Vencido;
    }

    /// <summary>
    /// Cancela el préstamo antes de que el usuario haya recogido el libro.
    /// </summary>
    /// <exception cref="InvalidOperationException">Si el préstamo ya está cerrado.</exception>
    public void Cancelar()
    {
        if (Estado != EstadoPrestamo.Activo)
            throw new InvalidOperationException(
                $"Solo se pueden cancelar préstamos activos. Estado actual: {Estado}.");

        Estado = EstadoPrestamo.Cancelado;
    }

    // ─────────────────────────────────────────
    //  Métodos de consulta
    // ─────────────────────────────────────────

    /// <summary>Indica si el préstamo está vencido o fue devuelto con retraso.</summary>
    public bool TieneRetraso()
        => Estado == EstadoPrestamo.Vencido || Estado == EstadoPrestamo.DevueltoConRetraso;

    /// <summary>
    /// Calcula los días de retraso al momento de la consulta.
    /// Si ya fue devuelto, usa la fecha real de devolución.
    /// </summary>
    /// <returns>Días de retraso; 0 si no hay retraso.</returns>
    public int ObtenerDiasRetraso()
    {
        var fechaReferencia = FechaDevolucion ?? DateTime.UtcNow;
        var diferencia = (fechaReferencia.Date - FechaLimite.Date).Days;
        return diferencia > 0 ? diferencia : 0;
    }

    /// <summary>Agrega o actualiza las notas del préstamo.</summary>
    /// <param name="notas">Texto con observaciones del bibliotecario.</param>
    public void AgregarNotas(string notas)
        => Notas = notas?.Trim() ?? string.Empty;

    /// <inheritdoc/>
    public override string ToString()
        => $"Préstamo #{Id} | Usuario: {UsuarioId} | Ejemplar: {EjemplarId} | " +
           $"Límite: {FechaLimite:dd/MM/yyyy} | Estado: {Estado}";
}
