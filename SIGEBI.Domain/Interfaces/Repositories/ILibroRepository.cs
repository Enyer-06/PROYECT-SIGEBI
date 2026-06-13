using SIGEBI.Domain.Entities.Biblioteca;

namespace SIGEBI.Domain.Interfaces.Repositories;

// Acceso a datos de libros: consultas del catálogo y operaciones CRUD.
public interface ILibroRepository
{
    Task<Libro?> ObtenerPorIdAsync(int id, CancellationToken cancellationToken = default);
    Task<Libro?> ObtenerPorISBNAsync(string isbn, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Libro>> ObtenerTodosAsync(CancellationToken cancellationToken = default);

    // Busca por título, autor o categoría.
    Task<IReadOnlyList<Libro>> BuscarAsync(string termino, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Libro>> ObtenerConEjemplaresDisponiblesAsync(CancellationToken cancellationToken = default);
    Task<bool> ExisteISBNAsync(string isbn, CancellationToken cancellationToken = default);

    Task AgregarAsync(Libro libro, CancellationToken cancellationToken = default);
    Task ActualizarAsync(Libro libro, CancellationToken cancellationToken = default);
    Task EliminarAsync(int id, CancellationToken cancellationToken = default);
}
