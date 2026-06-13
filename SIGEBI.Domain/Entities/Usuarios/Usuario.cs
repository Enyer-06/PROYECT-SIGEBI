using SIGEBI.Domain.Enums;
using SIGEBI.Domain.Exceptions;

namespace SIGEBI.Domain.Entities.Usuarios;

// Miembro registrado en la biblioteca. Decide si puede o no pedir préstamos.
public class Usuario
{
    public int Id { get; private set; }
    public string Nombres { get; private set; } = string.Empty;
    public string Apellidos { get; private set; } = string.Empty;
    public string Correo { get; private set; } = string.Empty;
    public string Matricula { get; private set; } = string.Empty;
    public TipoUsuario Tipo { get; private set; }
    public bool Activo { get; private set; }
    public int PrestamosActivos { get; private set; }
    public bool TienePenalizacionActiva { get; private set; }
    public DateTime FechaRegistro { get; private set; }

    // Cantidad de préstamos simultáneos permitidos según el tipo de usuario.
    private static readonly Dictionary<TipoUsuario, int> LimitesPrestamo = new()
    {
        { TipoUsuario.Estudiante,     3 },
        { TipoUsuario.Docente,        5 },
        { TipoUsuario.Administrativo, 3 },
        { TipoUsuario.Externo,        1 }
    };

    // Requerido por EF Core.
    private Usuario() { }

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

    // Indica si el usuario puede solicitar un nuevo préstamo.
    public bool EsElegible()
    {
        if (!Activo) return false;
        if (TienePenalizacionActiva) return false;

        var limite = LimitesPrestamo.GetValueOrDefault(Tipo, 1);
        return PrestamosActivos < limite;
    }

    // Igual que EsElegible pero lanzando excepciones con el motivo del rechazo.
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

    public void IncrementarPrestamosActivos()
    {
        PrestamosActivos++;
    }

    public void DecrementarPrestamosActivos()
    {
        if (PrestamosActivos > 0)
            PrestamosActivos--;
    }

    public void AplicarPenalizacion() => TienePenalizacionActiva = true;

    public void LevantarPenalizacion() => TienePenalizacionActiva = false;

    public void Desactivar() => Activo = false;

    public void Reactivar() => Activo = true;

    public void ActualizarCorreo(string nuevoCorreo)
    {
        if (string.IsNullOrWhiteSpace(nuevoCorreo))
            throw new ArgumentException("El correo no puede estar vacío.", nameof(nuevoCorreo));
        Correo = nuevoCorreo.Trim().ToLowerInvariant();
    }

    public string NombreCompleto => $"{Nombres} {Apellidos}".Trim();

    public int LimitePrestamosPermitidos
        => LimitesPrestamo.GetValueOrDefault(Tipo, 1);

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

    public override string ToString()
        => $"[{Matricula}] {NombreCompleto} ({Tipo}) — Elegible: {EsElegible()}";
}
