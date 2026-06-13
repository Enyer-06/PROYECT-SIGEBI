using SIGEBI.Domain.Entities.Prestamos;
using SIGEBI.Domain.Enums;

namespace SIGEBI.Domain.Interfaces.Repositories;

// Acceso a datos de préstamos y sus devoluciones.
public interface IPrestamoRepository
{
    Task<Prestamo?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Prestamo>> ObtenerActivosAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Prestamo>> ObtenerPorUsuarioAsync(int usuarioId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Prestamo>> ObtenerPorEjemplarAsync(int ejemplarId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Prestamo>> ObtenerPorEstadoAsync(EstadoPrestamo estado, CancellationToken cancellationToken = default);

    // Préstamos vencidos que aún no se han devuelto.
    Task<IReadOnlyList<Prestamo>> ObtenerVencidosAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Prestamo>> ObtenerPorFechaLimiteAsync(DateTime fecha, CancellationToken cancellationToken = default);

    Task<Devolucion?> ObtenerDevolucionPorPrestamoAsync(int prestamoId, CancellationToken cancellationToken = default);

    Task AgregarAsync(Prestamo prestamo, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Prestamo prestamo, CancellationToken cancellationToken = default);
    Task AgregarDevolucionAsync(Devolucion devolucion, CancellationToken cancellationToken = default);
}
