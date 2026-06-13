namespace SIGEBI.Domain.Entities.Biblioteca;

// Representa un título del catálogo. Un mismo libro puede tener varios ejemplares físicos.
public class Libro
{
    public int Id { get; private set; }
    public string ISBN { get; private set; } = string.Empty;
    public string Titulo { get; private set; } = string.Empty;
    public string Autor { get; private set; } = string.Empty;
    public string Categoria { get; private set; } = string.Empty;
    public int AnioPublicacion { get; private set; }
    public string Editorial { get; private set; } = string.Empty;
    public DateTime FechaRegistro { get; private set; }
    public bool Activo { get; private set; }

    public IReadOnlyList<Ejemplar> Ejemplares => _ejemplares.AsReadOnly();
    private readonly List<Ejemplar> _ejemplares = new();

    // Requerido por EF Core.
    private Libro() { }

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

    public void ActualizarISBN(string nuevoISBN)
    {
        if (string.IsNullOrWhiteSpace(nuevoISBN))
            throw new ArgumentException("El ISBN no puede estar vacío.", nameof(nuevoISBN));

        ISBN = nuevoISBN.Trim();
    }

    // Un libro desactivado no puede recibir nuevos préstamos.
    public void Desactivar() => Activo = false;

    public void Reactivar() => Activo = true;

    public int ObtenerEjemplaresDisponibles()
        => _ejemplares.Count(e => e.EstaDisponible());

    public bool TieneEjemplaresDisponibles()
        => _ejemplares.Any(e => e.EstaDisponible());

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

    public override string ToString()
        => $"[{ISBN}] {Titulo} — {Autor} ({AnioPublicacion})";
}
