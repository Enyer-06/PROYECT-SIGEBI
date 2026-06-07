using SIGEBI.Domain.Entities.Biblioteca;

namespace SIGEBI.Domain.Interfaces.Repositories;

/// <summary>
/// Contrato de acceso a datos para la entidad <see cref="Libro"/>.
/// Define las operaciones CRUD y las consultas específicas del catálogo bibliográfico.
/// </summary>
public interface ILibroRepository
{
    // ─────────────────────────────────────────
    //  Consultas
    // ─────────────────────────────────────────

    /// <summary>Obtiene un libro por su identificador único.</summary>
    /// <returns>El libro encontrado, o <c>null</c> si no existe.</returns>
    Task<Libro?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Obtiene un libro por su código ISBN.</summary>
    /// <returns>El libro encontrado, o <c>null</c> si no existe.</returns>
    Task<Libro?> ObtenerPorISBNAsync(string isbn, CancellationToken cancellationToken = default);

    /// <summary>Retorna el listado completo de libros del catálogo activo.</summary>
    Task<IReadOnlyList<Libro>> ObtenerTodosAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Busca libros que coincidan con el término en título, autor o categoría.
    /// </summary>
    /// <param name="termino">Texto a buscar.</param>
    Task<IReadOnlyList<Libro>> BuscarAsync(string termino, CancellationToken cancellationToken = default);

    /// <summary>Retorna todos los libros que tengan al menos un ejemplar disponible.</summary>
    Task<IReadOnlyList<Libro>> ObtenerConEjemplaresDisponiblesAsync(CancellationToken cancellationToken = default);

    /// <summary>Verifica si ya existe un libro registrado con el ISBN dado.</summary>
    Task<bool> ExisteISBNAsync(string isbn, CancellationToken cancellationToken = default);

    // ─────────────────────────────────────────
    //  Comandos
    // ─────────────────────────────────────────

    /// <summary>Persiste un nuevo libro en el repositorio.</summary>
    Task AgregarAsync(Libro libro, CancellationToken cancellationToken = default);

    /// <summary>Actualiza un libro existente en el repositorio.</summary>
    Task ActualizarAsync(Libro libro, CancellationToken cancellationToken = default);

    /// <summary>Elimina un libro del repositorio por su ID.</summary>
    Task EliminarAsync(int id, CancellationToken cancellationToken = default);
}
