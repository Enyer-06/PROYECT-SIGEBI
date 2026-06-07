using SIGEBI.Domain.Entities.Sanciones;
using SIGEBI.Domain.Enums;

namespace SIGEBI.Domain.Interfaces.Repositories;

/// <summary>
/// Contrato de acceso a datos para la entidad <see cref="Penalizacion"/>.
/// Define las operaciones para gestionar las sanciones de los usuarios.
/// </summary>
public interface IPenalizacionRepository
{
    // ─────────────────────────────────────────
    //  Consultas
    // ─────────────────────────────────────────

    /// <summary>Obtiene una penalización por su identificador único.</summary>
    Task<Penalizacion?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Retorna todas las penalizaciones de un usuario específico.</summary>
    Task<IReadOnlyList<Penalizacion>> ObtenerPorUsuarioAsync(int usuarioId, CancellationToken cancellationToken = default);

    /// <summary>Retorna las penalizaciones activas de un usuario.</summary>
    Task<IReadOnlyList<Penalizacion>> ObtenerActivasPorUsuarioAsync(int usuarioId, CancellationToken cancellationToken = default);

    /// <summary>Retorna todas las penalizaciones filtradas por estado.</summary>
    Task<IReadOnlyList<Penalizacion>> ObtenerPorEstadoAsync(EstadoPenalizacion estado, CancellationToken cancellationToken = default);

    /// <summary>Retorna la penalización asociada a un préstamo específico.</summary>
    Task<Penalizacion?> ObtenerPorPrestamoAsync(int prestamoId, CancellationToken cancellationToken = default);

    /// <summary>Verifica si un usuario tiene al menos una penalización activa.</summary>
    Task<bool> TieneActivaAsync(int usuarioId, CancellationToken cancellationToken = default);

    /// <summary>Calcula el monto total pendiente de pago de un usuario.</summary>
    Task<decimal> ObtenerDeudaTotalAsync(int usuarioId, CancellationToken cancellationToken = default);

    // ─────────────────────────────────────────
    //  Comandos
    // ─────────────────────────────────────────

    /// <summary>Persiste una nueva penalización en el repositorio.</summary>
    Task AgregarAsync(Penalizacion penalizacion, CancellationToken cancellationToken = default);

    /// <summary>Actualiza el estado y montos de una penalización existente.</summary>
    Task ActualizarAsync(Penalizacion penalizacion, CancellationToken cancellationToken = default);
}
