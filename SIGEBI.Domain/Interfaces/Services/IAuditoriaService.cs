namespace SIGEBI.Domain.Interfaces.Services;

// Registra las acciones del sistema sin atar el dominio a una tecnología de logging.
public interface IAuditoriaService
{
    Task RegistrarEventoAsync(string accion, string entidad, int entidadId,
                              int usuarioId, string detalles = "",
                              CancellationToken cancellationToken = default);

    Task RegistrarCreacionPrestamoAsync(int prestamoId, int usuarioId,
                                        int ejemplarId, int bibliotecarioId,
                                        CancellationToken cancellationToken = default);

    Task RegistrarDevolucionAsync(int prestamoId, int usuarioId,
                                  bool fueConRetraso, int diasRetraso,
                                  CancellationToken cancellationToken = default);

    Task RegistrarPenalizacionAsync(int penalizacionId, int usuarioId,
                                    decimal monto, string motivo,
                                    CancellationToken cancellationToken = default);

    Task RegistrarAccesoAsync(int usuarioId, string accion,
                              CancellationToken cancellationToken = default);

    Task<IReadOnlyList<string>> ObtenerHistorialAsync(string entidad, int entidadId,
                                                      CancellationToken cancellationToken = default);
}
