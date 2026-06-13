namespace SIGEBI.Domain.Interfaces.Services;

// Envío de alertas y recordatorios a los usuarios, sin depender de una mensajería concreta.
public interface INotificacionService
{
    Task NotificarVencimientoProximoAsync(int usuarioId, int prestamoId,
                                          int diasRestantes,
                                          CancellationToken cancellationToken = default);

    Task NotificarPrestamoVencidoAsync(int usuarioId, int prestamoId,
                                       int diasRetraso,
                                       CancellationToken cancellationToken = default);

    Task NotificarPenalizacionAplicadaAsync(int usuarioId, int penalizacionId,
                                            decimal montoTotal,
                                            CancellationToken cancellationToken = default);

    Task NotificarPenalizacionResueltaAsync(int usuarioId, int penalizacionId,
                                            CancellationToken cancellationToken = default);

    Task NotificarPrestamoRegistradoAsync(int usuarioId, int prestamoId,
                                          DateTime fechaLimite,
                                          CancellationToken cancellationToken = default);
}
