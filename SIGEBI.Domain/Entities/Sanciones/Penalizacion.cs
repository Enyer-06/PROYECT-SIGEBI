using SIGEBI.Domain.Enums;

namespace SIGEBI.Domain.Entities.Sanciones;

// Multa impuesta a un usuario por retraso o daño. Gestiona los abonos y la resolución de la deuda.
public class Penalizacion
{
    public int Id { get; private set; }
    public int UsuarioId { get; private set; }
    public int PrestamoId { get; private set; }
    public decimal MontoTotal { get; private set; }
    public decimal MontoAbonado { get; private set; }
    public EstadoPenalizacion Estado { get; private set; }
    public string Motivo { get; private set; } = string.Empty;
    public DateTime FechaCreacion { get; private set; }
    public DateTime? FechaResolucion { get; private set; }
    public int? AdministradorId { get; private set; }

    // Requerido por EF Core.
    private Penalizacion() { }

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

    public bool EstaActiva() => Estado == EstadoPenalizacion.Activa;

    public decimal MontoPendiente => MontoTotal - MontoAbonado;

    // Registra un abono. Si cubre el saldo, la penalización queda pagada.
    public void RegistrarAbono(decimal monto, int administradorId)
    {
        if (!EstaActiva())
            throw new InvalidOperationException(
                $"La penalización #{Id} ya fue resuelta (Estado: {Estado}). No se pueden registrar abonos.");

        if (monto <= 0)
            throw new ArgumentOutOfRangeException(
                nameof(monto), "El monto del abono debe ser mayor a cero.");

        // No se permite abonar más de lo que se debe.
        var abonoEfectivo = Math.Min(monto, MontoPendiente);
        MontoAbonado += abonoEfectivo;
        AdministradorId = administradorId;

        if (MontoPendiente <= 0)
            ResolverDeuda(administradorId, EstadoPenalizacion.Pagada);
    }

    public void MarcarComoPagada(int administradorId)
    {
        if (!EstaActiva())
            throw new InvalidOperationException(
                $"La penalización #{Id} ya fue resuelta con estado '{Estado}'.");

        MontoAbonado = MontoTotal;
        ResolverDeuda(administradorId, EstadoPenalizacion.Pagada);
    }

    // Condona la multa: el usuario queda exento del pago.
    public void Perdonar(int administradorId)
    {
        if (!EstaActiva())
            throw new InvalidOperationException(
                $"La penalización #{Id} ya fue resuelta con estado '{Estado}'.");

        ResolverDeuda(administradorId, EstadoPenalizacion.Perdonada);
    }

    public void EnviarACobranza()
    {
        if (!EstaActiva())
            throw new InvalidOperationException(
                $"Solo se pueden enviar a cobranza las penalizaciones activas. Estado actual: {Estado}.");

        Estado = EstadoPenalizacion.EnCobranza;
    }

    private void ResolverDeuda(int administradorId, EstadoPenalizacion nuevoEstado)
    {
        Estado = nuevoEstado;
        FechaResolucion = DateTime.UtcNow;
        AdministradorId = administradorId;
    }

    public override string ToString()
        => $"Penalización #{Id} | Usuario: {UsuarioId} | " +
           $"Monto: {MontoTotal:C} | Pendiente: {MontoPendiente:C} | Estado: {Estado}";
}
