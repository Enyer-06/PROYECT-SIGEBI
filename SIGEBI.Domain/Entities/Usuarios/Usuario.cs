using SIGEBI.Domain.Enums;
using SIGEBI.Domain.Exceptions;

namespace SIGEBI.Domain.Entities.Usuarios;

/// <summary>
/// Representa a un miembro registrado en el sistema de la biblioteca.
/// Aplica la regla de negocio <see cref="EsElegible"/> para determinar
/// si el usuario puede realizar préstamos.
/// </summary>
public class Usuario
{
    // ─────────────────────────────────────────
    //  Propiedades
    // ─────────────────────────────────────────

    /// <summary>Identificador único del usuario.</summary>
    public int Id { get; private set; }

    /// <summary>Nombres del usuario.</summary>
    public string Nombres { get; private set; } = string.Empty;

    /// <summary>Apellidos del usuario.</summary>
    public string Apellidos { get; private set; } = string.Empty;

    /// <summary>Correo electrónico institucional del usuario.</summary>
    public string Correo { get; private set; } = string.Empty;

    /// <summary>Número de matrícula o cédula de identidad del usuario.</summary>
    public string Matricula { get; private set; } = string.Empty;

    /// <summary>Tipo de usuario según su perfil institucional.</summary>
    public TipoUsuario Tipo { get; private set; }

    /// <summary>Indica si la cuenta del usuario está activa en el sistema.</summary>
    public bool Activo { get; private set; }

    /// <summary>Número de préstamos activos que tiene el usuario actualmente.</summary>
    public int PrestamosActivos { get; private set; }

    /// <summary>Indica si el usuario tiene al menos una penalización vigente.</summary>
    public bool TienePenalizacionActiva { get; private set; }

    /// <summary>Fecha de registro del usuario en el sistema.</summary>
    public DateTime FechaRegistro { get; private set; }

    // ─────────────────────────────────────────
    //  Límites de préstamo por tipo de usuario
    // ─────────────────────────────────────────

    private static readonly Dictionary<TipoUsuario, int> LimitesPrestamo = new()
    {
        { TipoUsuario.Estudiante,     3 },
        { TipoUsuario.Docente,        5 },
        { TipoUsuario.Administrativo, 3 },
        { TipoUsuario.Externo,        1 }
    };

    // ─────────────────────────────────────────
    //  Constructores
    // ─────────────────────────────────────────

    /// <summary>Constructor requerido por frameworks ORM.</summary>
    private Usuario() { }

    /// <summary>
    /// Crea un nuevo usuario del sistema de biblioteca.
    /// </summary>
    /// <param name="nombres">Nombres del usuario.</param>
    /// <param name="apellidos">Apellidos del usuario.</param>
    /// <param name="correo">Correo electrónico único.</param>
    /// <param name="matricula">Matrícula o cédula del usuario.</param>
    /// <param name="tipo">Tipo de usuario según perfil.</param>
    /// <exception cref="ArgumentException">Si algún campo obligatorio está vacío.</exception>
    public Usuario(string nombres, string apellidos, string correo,
                   string matricula, TipoUsuario tipo)
    {
        ValidarDatos(nombres, apellidos, correo, matricula);

        Nombres = nombres.Trim();
        Apellidos = apellidos.Trim();
        Correo = correo.Trim().ToLowerInvariant();
        Matricula = matricula.Trim().ToUpperInvariant();
        Tipo = tipo;
        Activo = true;
        PrestamosActivos = 0;
        TienePenalizacionActiva = false;
        FechaRegistro = DateTime.UtcNow;
    }

    // ─────────────────────────────────────────
    //  Regla de negocio: Elegibilidad
    // ─────────────────────────────────────────

    /// <summary>
    /// Verifica si el usuario puede solicitar un nuevo préstamo.
    /// Un usuario es elegible si:
    /// <list type="bullet">
    ///   <item><description>Su cuenta está activa.</description></item>
    ///   <item><description>No tiene penalizaciones vigentes.</description></item>
    ///   <item><description>No ha superado el límite de préstamos simultáneos.</description></item>
    /// </list>
    /// </summary>
    /// <returns><c>true</c> si el usuario cumple todos los criterios.</returns>
    public bool EsElegible()
    {
        if (!Activo) return false;
        if (TienePenalizacionActiva) return false;

        var limite = LimitesPrestamo.GetValueOrDefault(Tipo, 1);
        return PrestamosActivos < limite;
    }

    /// <summary>
    /// Valida la elegibilidad y lanza excepciones descriptivas si no la cumple.
    /// Usado por los casos de uso antes de crear un préstamo.
    /// </summary>
    /// <exception cref="PenalizacionActivaException">Si tiene penalización vigente.</exception>
    /// <exception cref="UsuarioNoElegibleException">Si excedió el límite o está inactivo.</exception>
    public void ValidarElegibilidad()
    {
        if (!Activo)
            throw new UsuarioNoElegibleException(Id,
                $"El usuario '{NombreCompleto}' tiene la cuenta desactivada.");

        if (TienePenalizacionActiva)
            throw new PenalizacionActivaException(Id,
                $"El usuario '{NombreCompleto}' tiene una penalización activa " +
                "y no puede realizar préstamos hasta saldarla.");

        var limite = LimitesPrestamo.GetValueOrDefault(Tipo, 1);
        if (PrestamosActivos >= limite)
            throw new UsuarioNoElegibleException(Id,
                $"El usuario '{NombreCompleto}' ha alcanzado el límite de " +
                $"{limite} préstamo(s) simultáneo(s) para su perfil ({Tipo}).");
    }

    // ─────────────────────────────────────────
    //  Métodos de actualización de estado
    // ─────────────────────────────────────────

    /// <summary>Incrementa en uno el contador de préstamos activos.</summary>
    public void IncrementarPrestamosActivos()
    {
        PrestamosActivos++;
    }

    /// <summary>Decrementa en uno el contador de préstamos activos (al devolver un libro).</summary>
    public void DecrementarPrestamosActivos()
    {
        if (PrestamosActivos > 0)
            PrestamosActivos--;
    }

    /// <summary>Marca que el usuario tiene una penalización activa.</summary>
    public void AplicarPenalizacion() => TienePenalizacionActiva = true;

    /// <summary>Quita la marca de penalización activa (cuando se salda la deuda).</summary>
    public void LevantarPenalizacion() => TienePenalizacionActiva = false;

    /// <summary>Desactiva la cuenta del usuario.</summary>
    public void Desactivar() => Activo = false;

    /// <summary>Reactiva la cuenta del usuario.</summary>
    public void Reactivar() => Activo = true;

    /// <summary>Actualiza el correo electrónico del usuario.</summary>
    public void ActualizarCorreo(string nuevoCorreo)
    {
        if (string.IsNullOrWhiteSpace(nuevoCorreo))
            throw new ArgumentException("El correo no puede estar vacío.", nameof(nuevoCorreo));
        Correo = nuevoCorreo.Trim().ToLowerInvariant();
    }

    // ─────────────────────────────────────────
    //  Propiedades calculadas
    // ─────────────────────────────────────────

    /// <summary>Nombre completo del usuario (Nombres + Apellidos).</summary>
    public string NombreCompleto => $"{Nombres} {Apellidos}".Trim();

    /// <summary>Límite de préstamos simultáneos según el tipo de usuario.</summary>
    public int LimitePrestamosPermitidos
        => LimitesPrestamo.GetValueOrDefault(Tipo, 1);

    // ─────────────────────────────────────────
    //  Métodos privados
    // ─────────────────────────────────────────

    private static void ValidarDatos(string nombres, string apellidos,
                                     string correo, string matricula)
    {
        if (string.IsNullOrWhiteSpace(nombres))
            throw new ArgumentException("Los nombres no pueden estar vacíos.", nameof(nombres));
        if (string.IsNullOrWhiteSpace(apellidos))
            throw new ArgumentException("Los apellidos no pueden estar vacíos.", nameof(apellidos));
        if (string.IsNullOrWhiteSpace(correo))
            throw new ArgumentException("El correo no puede estar vacío.", nameof(correo));
        if (string.IsNullOrWhiteSpace(matricula))
            throw new ArgumentException("La matrícula no puede estar vacía.", nameof(matricula));
    }

    /// <inheritdoc/>
    public override string ToString()
        => $"[{Matricula}] {NombreCompleto} ({Tipo}) — Elegible: {EsElegible()}";
}
