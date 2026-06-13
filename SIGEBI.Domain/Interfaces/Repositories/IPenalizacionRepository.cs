using SIGEBI.Domain.Entities.Sanciones;
using SIGEBI.Domain.Enums;

namespace SIGEBI.Domain.Interfaces.Repositories;

// Acceso a datos de las penalizaciones de los usuarios.
public interface IPenalizacionRepository
{
    Task<Penalizacion?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Penalizacion>> ObtenerPorUsuarioAsync(int usuarioId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Penalizacion>> ObtenerActivasPorUsuarioAsync(int usuarioId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Penalizacion>> ObtenerPorEstadoAsync(EstadoPenalizacion estado, CancellationToken cancellationToken = default);
    Task<Penalizacion?> ObtenerPorPrestamoAsync(int prestamoId, CancellationToken cancellationToken = default);
    Task<bool> TieneActivaAsync(int usuarioId, CancellationToken cancellationToken = default);

    // Suma de todo lo que el usuario debe.
    Task<decimal> ObtenerDeudaTotalAsync(int usuarioId, CancellationToken cancellationToken = default);

    Task AgregarAsync(Penalizacion penalizacion, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Penalizacion penalizacion, CancellationToken cancellationToken = default);
}
