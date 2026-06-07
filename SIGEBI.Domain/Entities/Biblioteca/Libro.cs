using SIGEBI.Domain.Exceptions;

namespace SIGEBI.Domain.Entities.Biblioteca;

/// <summary>
/// Representa un título bibliográfico en el catálogo de la biblioteca.
/// Encapsula la información descriptiva de un libro y controla su actualización.
/// </summary>
public class Libro
{
    // ─────────────────────────────────────────
    //  Propiedades (solo lectura desde afuera)
    // ─────────────────────────────────────────

    /// <summary>Identificador único de la base de datos.</summary>
    public int Id { get; private set; }

    /// <summary>Código ISBN del libro (10 o 13 dígitos).</summary>
    public string ISBN { get; private set; } = string.Empty;

    /// <summary>Título completo del libro.</summary>
    public string Titulo { get; private set; } = string.Empty;

    /// <summary>Nombre del autor o autores del libro.</summary>
    public string Autor { get; private set; } = string.Empty;

    /// <summary>Categoría o género temático del libro.</summary>
    public string Categoria { get; private set; } = string.Empty;

    /// <summary>Año de publicación original del libro.</summary>
    public int AnioPublicacion { get; private set; }

    /// <summary>Nombre de la editorial que publicó el libro.</summary>
    public string Editorial { get; private set; } = string.Empty;

    /// <summary>Fecha en que el libro fue registrado en el sistema.</summary>
    public DateTime FechaRegistro { get; private set; }

    /// <summary>Indica si el libro está activo en el catálogo.</summary>
    public bool Activo { get; private set; }

    /// <summary>Colección de ejemplares físicos que corresponden a este título.</summary>
    public IReadOnlyList<Ejemplar> Ejemplares => _ejemplares.AsReadOnly();
    private readonly List<Ejemplar> _ejemplares = new();

    // ─────────────────────────────────────────
    //  Constructores
    // ─────────────────────────────────────────

    /// <summary>Constructor requerido por frameworks ORM (EF Core, Dapper, etc.).</summary>
    private Libro() { }

    /// <summary>
    /// Crea un nuevo libro con todos los datos requeridos para su registro.
    /// </summary>
    /// <param name="isbn">Código ISBN único del libro.</param>
    /// <param name="titulo">Título del libro.</param>
    /// <param name="autor">Nombre del autor.</param>
    /// <param name="categoria">Categoría temática.</param>
    /// <param name="anioPublicacion">Año de publicación.</param>
    /// <param name="editorial">Nombre de la editorial.</param>
    /// <exception cref="ArgumentException">Si algún campo obligatorio está vacío.</exception>
    public Libro(string isbn, string titulo, string autor, string categoria,
                 int anioPublicacion, string editorial)
    {
        ValidarCamposObligatorios(isbn, titulo, autor, categoria);

        ISBN = isbn.Trim();
        Titulo = titulo.Trim();
        Autor = autor.Trim();
        Categoria = categoria.Trim();
        AnioPublicacion = anioPublicacion;
        Editorial = editorial?.Trim() ?? string.Empty;
        FechaRegistro = DateTime.UtcNow;
        Activo = true;
    }

    // ─────────────────────────────────────────
    //  Métodos de actualización
    // ─────────────────────────────────────────

    /// <summary>
    /// Actualiza la información bibliográfica del libro.
    /// </summary>
    /// <param name="titulo">Nuevo título.</param>
    /// <param name="autor">Nuevo autor.</param>
    /// <param name="categoria">Nueva categoría.</param>
    /// <param name="editorial">Nueva editorial.</param>
    /// <exception cref="ArgumentException">Si algún campo obligatorio está vacío.</exception>
    public void ActualizarInformacion(string titulo, string autor,
                                      string categoria, string editorial)
    {
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("El título del libro no puede estar vacío.", nameof(titulo));
        if (string.IsNullOrWhiteSpace(autor))
            throw new ArgumentException("El autor del libro no puede estar vacío.", nameof(autor));
        if (string.IsNullOrWhiteSpace(categoria))
            throw new ArgumentException("La categoría no puede estar vacía.", nameof(categoria));

        Titulo = titulo.Trim();
        Autor = autor.Trim();
        Categoria = categoria.Trim();
        Editorial = editorial?.Trim() ?? string.Empty;
    }

    /// <summary>
    /// Actualiza el código ISBN del libro.
    /// </summary>
    /// <param name="nuevoISBN">El nuevo ISBN a asignar.</param>
    /// <exception cref="ArgumentException">Si el ISBN está vacío.</exception>
    public void ActualizarISBN(string nuevoISBN)
    {
        if (string.IsNullOrWhiteSpace(nuevoISBN))
            throw new ArgumentException("El ISBN no puede estar vacío.", nameof(nuevoISBN));

        ISBN = nuevoISBN.Trim();
    }

    /// <summary>
    /// Desactiva el libro del catálogo activo de la biblioteca.
    /// Un libro desactivado no puede recibir nuevos préstamos.
    /// </summary>
    public void Desactivar() => Activo = false;

    /// <summary>
    /// Reactiva un libro previamente desactivado en el catálogo.
    /// </summary>
    public void Reactivar() => Activo = true;

    // ─────────────────────────────────────────
    //  Métodos de consulta
    // ─────────────────────────────────────────

    /// <summary>
    /// Retorna la cantidad de ejemplares disponibles para préstamo.
    /// </summary>
    public int ObtenerEjemplaresDisponibles()
        => _ejemplares.Count(e => e.EstaDisponible());

    /// <summary>
    /// Indica si existe al menos un ejemplar disponible para préstamo.
    /// </summary>
    public bool TieneEjemplaresDisponibles()
        => _ejemplares.Any(e => e.EstaDisponible());

    // ─────────────────────────────────────────
    //  Métodos privados de validación
    // ─────────────────────────────────────────

    private static void ValidarCamposObligatorios(string isbn, string titulo,
                                                   string autor, string categoria)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            throw new ArgumentException("El ISBN no puede estar vacío.", nameof(isbn));
        if (string.IsNullOrWhiteSpace(titulo))
            throw new ArgumentException("El título no puede estar vacío.", nameof(titulo));
        if (string.IsNullOrWhiteSpace(autor))
            throw new ArgumentException("El autor no puede estar vacío.", nameof(autor));
        if (string.IsNullOrWhiteSpace(categoria))
            throw new ArgumentException("La categoría no puede estar vacía.", nameof(categoria));
    }

    /// <inheritdoc/>
    public override string ToString()
        => $"[{ISBN}] {Titulo} — {Autor} ({AnioPublicacion})";
}
