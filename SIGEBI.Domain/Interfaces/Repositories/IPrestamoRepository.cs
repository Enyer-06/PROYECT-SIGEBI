using SIGEBI.Domain.Entities.Prestamos;
using SIGEBI.Domain.Enums;

namespace SIGEBI.Domain.Interfaces.Repositories;

/// <summary>
/// Contrato de acceso a datos para las entidades <see cref="Prestamo"/> y <see cref="Devolucion"/>.
/// Define las operaciones necesarias para gestionar el ciclo completo de préstamos.
/// </summary>
public interface IPrestamoRepository
{
    // ─────────────────────────────────────────
    //  Consultas de Préstamos
    // ─────────────────────────────────────────

    /// <summary>Obtiene un préstamo por su identificador único.</summary>
    Task<Prestamo?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Retorna todos los préstamos activos en el sistema.</summary>
    Task<IReadOnlyList<Prestamo>> ObtenerActivosAsync(CancellationToken cancellationToken = default);

    /// <summary>Retorna los préstamos de un usuario específico.</summary>
    Task<IReadOnlyList<Prestamo>> ObtenerPorUsuarioAsync(int usuarioId, CancellationToken cancellationToken = default);

    /// <summary>Retorna los préstamos de un ejemplar específico.</summary>
    Task<IReadOnlyList<Prestamo>> ObtenerPorEjemplarAsync(int ejemplarId, CancellationToken cancellationToken = default);

    /// <summary>Retorna los préstamos con un estado específico.</summary>
    Task<IReadOnlyList<Prestamo>> ObtenerPorEstadoAsync(EstadoPrestamo estado, CancellationToken cancellationToken = default);

    /// <summary>Retorna los préstamos que han vencido y aún no han sido devueltos.</summary>
    Task<IReadOnlyList<Prestamo>> ObtenerVencidosAsync(CancellationToken cancellationToken = default);

    /// <summary>Retorna los préstamos cuya fecha límite es igual a la fecha proporcionada.</summary>
    Task<IReadOnlyList<Prestamo>> ObtenerPorFechaLimiteAsync(DateTime fecha, CancellationToken cancellationToken = default);

    // ─────────────────────────────────────────
    //  Consultas de Devoluciones
    // ─────────────────────────────────────────

    /// <summary>Obtiene el registro de devolución asociado a un préstamo.</summary>
    Task<Devolucion?> ObtenerDevolucionPorPrestamoAsync(int prestamoId, CancellationToken cancellationToken = default);

    // ─────────────────────────────────────────
    //  Comandos
    // ─────────────────────────────────────────

    /// <summary>Persiste un nuevo préstamo en el repositorio.</summary>
    Task AgregarAsync(Prestamo prestamo, CancellationToken cancellationToken = default);

    /// <summary>Actualiza el estado y datos de un préstamo existente.</summary>
    Task ActualizarAsync(Prestamo prestamo, CancellationToken cancellationToken = default);

    /// <summary>Persiste el registro de una devolución.</summary>
    Task AgregarDevolucionAsync(Devolucion devolucion, CancellationToken cancellationToken = default);
}
