using SIGEBI.Domain.Entities.Usuarios;
using SIGEBI.Domain.Enums;

namespace SIGEBI.Domain.Interfaces.Repositories;

// Acceso a datos de los usuarios de la biblioteca.
public interface IUsuarioRepository
{
    Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Usuario?> ObtenerPorMatriculaAsync(string matricula, CancellationToken cancellationToken = default);
    Task<Usuario?> ObtenerPorCorreoAsync(string correo, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Usuario>> ObtenerTodosAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Usuario>> ObtenerPorTipoAsync(TipoUsuario tipo, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Usuario>> ObtenerElegiblesAsync(CancellationToken cancellationToken = default);
    Task<bool> ExisteMatriculaAsync(string matricula, CancellationToken cancellationToken = default);
    Task<bool> ExisteCorreoAsync(string correo, CancellationToken cancellationToken = default);

    Task AgregarAsync(Usuario usuario, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Usuario usuario, CancellationToken cancellationToken = default);
    Task EliminarAsync(int id, CancellationToken cancellationToken = default);
}
