using SIGEBI.Domain.Entities.Usuarios;
using SIGEBI.Domain.Enums;

namespace SIGEBI.Domain.Interfaces.Repositories;

/// <summary>
/// Contrato de acceso a datos para la entidad <see cref="Usuario"/>.
/// Define las operaciones para gestionar los miembros de la biblioteca.
/// </summary>
public interface IUsuarioRepository
{
    // ─────────────────────────────────────────
    //  Consultas
    // ─────────────────────────────────────────

    /// <summary>Obtiene un usuario por su identificador único.</summary>
    Task<Usuario?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Obtiene un usuario por su matrícula o cédula.</summary>
    Task<Usuario?> ObtenerPorMatriculaAsync(string matricula, CancellationToken cancellationToken = default);

    /// <summary>Obtiene un usuario por su correo electrónico.</summary>
    Task<Usuario?> ObtenerPorCorreoAsync(string correo, CancellationToken cancellationToken = default);

    /// <summary>Retorna todos los usuarios registrados en el sistema.</summary>
    Task<IReadOnlyList<Usuario>> ObtenerTodosAsync(CancellationToken cancellationToken = default);

    /// <summary>Retorna los usuarios filtrados por tipo.</summary>
    Task<IReadOnlyList<Usuario>> ObtenerPorTipoAsync(TipoUsuario tipo, CancellationToken cancellationToken = default);

    /// <summary>Retorna todos los usuarios activos y elegibles para préstamos.</summary>
    Task<IReadOnlyList<Usuario>> ObtenerElegiblesAsync(CancellationToken cancellationToken = default);

    /// <summary>Verifica si ya existe un usuario con la matrícula dada.</summary>
    Task<bool> ExisteMatriculaAsync(string matricula, CancellationToken cancellationToken = default);

    /// <summary>Verifica si ya existe un usuario con el correo dado.</summary>
    Task<bool> ExisteCorreoAsync(string correo, CancellationToken cancellationToken = default);

    // ─────────────────────────────────────────
    //  Comandos
    // ─────────────────────────────────────────

    /// <summary>Persiste un nuevo usuario en el repositorio.</summary>
    Task AgregarAsync(Usuario usuario, CancellationToken cancellationToken = default);

    /// <summary>Actualiza los datos de un usuario existente.</summary>
    Task ActualizarAsync(Usuario usuario, CancellationToken cancellationToken = default);

    /// <summary>Elimina un usuario del repositorio (lógicamente o físicamente).</summary>
    Task EliminarAsync(int id, CancellationToken cancellationToken = default);
}
