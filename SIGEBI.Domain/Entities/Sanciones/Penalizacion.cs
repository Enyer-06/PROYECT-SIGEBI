using SIGEBI.Domain.Enums;

namespace SIGEBI.Domain.Entities.Sanciones;

/// <summary>
/// Representa una penalización económica impuesta a un usuario
/// por devolver libros con retraso o causarles daños.
/// Controla multas activas y el proceso de resolución de deudas.
/// </summary>
public class Penalizacion
{
    // ─────────────────────────────────────────
    //  Propiedades
    // ─────────────────────────────────────────

    /// <summary>Identificador único de la penalización.</summary>
    public int Id { get; private set; }

    /// <summary>Identificador del usuario penalizado.</summary>
    public int UsuarioId { get; private set; }

    /// <summary>Identificador del préstamo que generó la penalización.</summary>
    public int PrestamoId { get; private set; }

    /// <summary>Monto total de la multa en la moneda local.</summary>
    public decimal MontoTotal { get; private set; }

    /// <summary>Monto ya abonado por el usuario hacia la deuda.</summary>
    public decimal MontoAbonado { get; private set; }

    /// <summary>Estado actual de la penalización.</summary>
    public EstadoPenalizacion Estado { get; private set; }

    /// <summary>Motivo que originó la penalización (retraso, daño, pérdida, etc.).</summary>
    public string Motivo { get; private set; } = string.Empty;

    /// <summary>Fecha en que se registró la penalización en el sistema.</summary>
    public DateTime FechaCreacion { get; private set; }

    /// <summary>Fecha en que la penalización fue resuelta. Nulo si sigue activa.</summary>
    public DateTime? FechaResolucion { get; private set; }

    /// <summary>Identificador del administrador que procesó el pago o condonación.</summary>
    public int? AdministradorId { get; private set; }

    // ─────────────────────────────────────────
    //  Constructores
    // ─────────────────────────────────────────

    /// <summary>Constructor requerido por frameworks ORM.</summary>
    private Penalizacion() { }

    /// <summary>
    /// Crea una nueva penalización para un usuario.
    /// </summary>
    /// <param name="usuarioId">ID del usuario penalizado.</param>
    /// <param name="prestamoId">ID del préstamo que generó la penalización.</param>
    /// <param name="montoTotal">Monto total de la multa.</param>
    /// <param name="motivo">Descripción del motivo de la penalización.</param>
    /// <exception cref="ArgumentOutOfRangeException">Si el monto es menor o igual a cero.</exception>
    /// <exception cref="ArgumentException">Si el motivo está vacío.</exception>
    public Penalizacion(int usuarioId, int prestamoId, decimal montoTotal, string motivo)
    {
        if (montoTotal <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(montoTotal), "El monto de la penalización debe ser mayor a cero.");

        if (string.IsNullOrWhiteSpace(motivo))
            throw new ArgumentException(
                "El motivo de la penalización no puede estar vacío.", nameof(motivo));

        UsuarioId = usuarioId;
        PrestamoId = prestamoId;
        MontoTotal = montoTotal;
        MontoAbonado = 0;
        Motivo = motivo.Trim();
        Estado = EstadoPenalizacion.Activa;
        FechaCreacion = DateTime.UtcNow;
    }

    // ─────────────────────────────────────────
    //  Control de multas activas
    // ─────────────────────────────────────────

    /// <summary>
    /// Indica si la penalización sigue sin ser resuelta.
    /// </summary>
    public bool EstaActiva() => Estado == EstadoPenalizacion.Activa;

    /// <summary>Monto pendiente de pago (diferencia entre total y lo abonado).</summary>
    public decimal MontoPendiente => MontoTotal - MontoAbonado;

    /// <summary>
    /// Registra un abono parcial o total a la multa.
    /// Si el abono cubre el saldo total, resuelve automáticamente la deuda.
    /// </summary>
    /// <param name="monto">Cantidad abonada. Debe ser mayor a cero.</param>
    /// <param name="administradorId">ID del administrador que registra el pago.</param>
    /// <exception cref="InvalidOperationException">Si la penalización ya fue resuelta.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Si el monto es cero o negativo.</exception>
    public void RegistrarAbono(decimal monto, int administradorId)
    {
        if (!EstaActiva())
            throw new InvalidOperationException(
                $"La penalización #{Id} ya fue resuelta (Estado: {Estado}). No se pueden registrar abonos.");

        if (monto <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(monto), "El monto del abono debe ser mayor a cero.");

        // No permitir abonar más de lo que se debe
        var abonoEfectivo = Math.Min(monto, MontoPendiente);
        MontoAbonado += abonoEfectivo;
        AdministradorId = administradorId;

        if (MontoPendiente <= 0)
            ResolverDeuda(administradorId, EstadoPenalizacion.Pagada);
    }

    // ─────────────────────────────────────────
    //  Resolución de deudas
    // ─────────────────────────────────────────

    /// <summary>
    /// Marca la penalización como pagada en su totalidad.
    /// </summary>
    /// <param name="administradorId">ID del administrador que confirma el pago.</param>
    /// <exception cref="InvalidOperationException">Si la penalización ya fue resuelta.</exception>
    public void MarcarComoPagada(int administradorId)
    {
        if (!EstaActiva())
            throw new InvalidOperationException(
                $"La penalización #{Id} ya fue resuelta con estado '{Estado}'.");

        MontoAbonado = MontoTotal;
        ResolverDeuda(administradorId, EstadoPenalizacion.Pagada);
    }

    /// <summary>
    /// Condona la penalización, eximiendo al usuario del pago.
    /// Solo puede ser ejecutado por un administrador con los permisos correspondientes.
    /// </summary>
    /// <param name="administradorId">ID del administrador que otorga la condonación.</param>
    /// <exception cref="InvalidOperationException">Si la penalización ya fue resuelta.</exception>
    public void Perdonar(int administradorId)
    {
        if (!EstaActiva())
            throw new InvalidOperationException(
                $"La penalización #{Id} ya fue resuelta con estado '{Estado}'.");

        ResolverDeuda(administradorId, EstadoPenalizacion.Perdonada);
    }

    /// <summary>
    /// Envía la penalización a cobranza externa cuando no ha sido pagada en el plazo.
    /// </summary>
    public void EnviarACobranza()
    {
        if (!EstaActiva())
            throw new InvalidOperationException(
                $"Solo se pueden enviar a cobranza las penalizaciones activas. Estado actual: {Estado}.");

        Estado = EstadoPenalizacion.EnCobranza;
    }

    // ─────────────────────────────────────────
    //  Métodos privados
    // ─────────────────────────────────────────

    private void ResolverDeuda(int administradorId, EstadoPenalizacion nuevoEstado)
    {
        Estado = nuevoEstado;
        FechaResolucion = DateTime.UtcNow;
        AdministradorId = administradorId;
    }

    /// <inheritdoc/>
    public override string ToString()
        => $"Penalización #{Id} | Usuario: {UsuarioId} | " +
           $"Monto: {MontoTotal:C} | Pendiente: {MontoPendiente:C} | Estado: {Estado}";
}
