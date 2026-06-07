namespace SIGEBI.Domain.Interfaces.Services;

/// <summary>
/// Contrato para el servicio de notificaciones del sistema SIGEBI.
/// Permite enviar alertas y recordatorios a los usuarios sin acoplar
/// el dominio a ninguna tecnología de mensajería específica.
/// </summary>
public interface INotificacionService
{
    /// <summary>
    /// Envía un recordatorio de devolución próxima al usuario.
    /// </summary>
    /// <param name="usuarioId">ID del usuario destinatario.</param>
    /// <param name="prestamoId">ID del préstamo que está por vencer.</param>
    /// <param name="diasRestantes">Días que quedan para la fecha límite.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    Task NotificarVencimientoProximoAsync(int usuarioId, int prestamoId,
                                          int diasRestantes,
                                          CancellationToken cancellationToken = default);

    /// <summary>
    /// Notifica al usuario que su préstamo ha vencido y debe devolver el libro.
    /// </summary>
    /// <param name="usuarioId">ID del usuario moroso.</param>
    /// <param name="prestamoId">ID del préstamo vencido.</param>
    /// <param name="diasRetraso">Cantidad de días de retraso acumulados.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    Task NotificarPrestamoVencidoAsync(int usuarioId, int prestamoId,
                                       int diasRetraso,
                                       CancellationToken cancellationToken = default);

    /// <summary>
    /// Notifica al usuario que se le ha aplicado una penalización.
    /// </summary>
    /// <param name="usuarioId">ID del usuario penalizado.</param>
    /// <param name="penalizacionId">ID de la penalización generada.</param>
    /// <param name="montoTotal">Monto total de la multa.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    Task NotificarPenalizacionAplicadaAsync(int usuarioId, int penalizacionId,
                                            decimal montoTotal,
                                            CancellationToken cancellationToken = default);

    /// <summary>
    /// Notifica al usuario que su penalización ha sido resuelta y puede volver a pedir libros.
    /// </summary>
    /// <param name="usuarioId">ID del usuario beneficiado.</param>
    /// <param name="penalizacionId">ID de la penalización resuelta.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    Task NotificarPenalizacionResueltaAsync(int usuarioId, int penalizacionId,
                                            CancellationToken cancellationToken = default);

    /// <summary>
    /// Envía la confirmación de que un préstamo ha sido registrado exitosamente.
    /// </summary>
    /// <param name="usuarioId">ID del usuario.</param>
    /// <param name="prestamoId">ID del préstamo registrado.</param>
    /// <param name="fechaLimite">Fecha límite de devolución.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    Task NotificarPrestamoRegistradoAsync(int usuarioId, int prestamoId,
                                          DateTime fechaLimite,
                                          CancellationToken cancellationToken = default);
}
