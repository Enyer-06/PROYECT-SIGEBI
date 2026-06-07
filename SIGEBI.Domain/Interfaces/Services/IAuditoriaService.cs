namespace SIGEBI.Domain.Interfaces.Services;

/// <summary>
/// Contrato para el servicio de auditoría del sistema SIGEBI.
/// Registra todas las acciones relevantes realizadas por usuarios y operadores
/// sin acoplar el dominio a una implementación de logging específica.
/// </summary>
public interface IAuditoriaService
{
    /// <summary>
    /// Registra un evento de auditoría genérico en el sistema.
    /// </summary>
    /// <param name="accion">Nombre de la acción ejecutada (ej: "CrearPrestamo").</param>
    /// <param name="entidad">Nombre de la entidad afectada (ej: "Prestamo").</param>
    /// <param name="entidadId">Identificador de la entidad afectada.</param>
    /// <param name="usuarioId">ID del usuario o sistema que ejecutó la acción.</param>
    /// <param name="detalles">Información adicional en formato de texto o JSON.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    Task RegistrarEventoAsync(string accion, string entidad, int entidadId,
                              int usuarioId, string detalles = "",
                              CancellationToken cancellationToken = default);

    /// <summary>
    /// Registra la creación de un préstamo en el log de auditoría.
    /// </summary>
    Task RegistrarCreacionPrestamoAsync(int prestamoId, int usuarioId,
                                        int ejemplarId, int bibliotecarioId,
                                        CancellationToken cancellationToken = default);

    /// <summary>
    /// Registra la devolución de un ejemplar en el log de auditoría.
    /// </summary>
    Task RegistrarDevolucionAsync(int prestamoId, int usuarioId,
                                  bool fueConRetraso, int diasRetraso,
                                  CancellationToken cancellationToken = default);

    /// <summary>
    /// Registra la aplicación de una penalización en el log de auditoría.
    /// </summary>
    Task RegistrarPenalizacionAsync(int penalizacionId, int usuarioId,
                                    decimal monto, string motivo,
                                    CancellationToken cancellationToken = default);

    /// <summary>
    /// Registra el acceso de un usuario al sistema.
    /// </summary>
    Task RegistrarAccesoAsync(int usuarioId, string accion,
                              CancellationToken cancellationToken = default);

    /// <summary>
    /// Retorna el historial de auditoría de una entidad específica.
    /// </summary>
    /// <param name="entidad">Nombre de la entidad.</param>
    /// <param name="entidadId">ID de la entidad.</param>
    /// <param name="cancellationToken">Token de cancelación.</param>
    Task<IReadOnlyList<string>> ObtenerHistorialAsync(string entidad, int entidadId,
                                                      CancellationToken cancellationToken = default);
}
