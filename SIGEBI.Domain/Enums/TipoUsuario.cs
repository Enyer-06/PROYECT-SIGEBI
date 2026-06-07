namespace SIGEBI.Domain.Enums;

/// <summary>
/// Clasifica a los usuarios del sistema según su perfil institucional.
/// </summary>
public enum TipoUsuario
{
    /// <summary>Estudiante de grado o postgrado de la institución.</summary>
    Estudiante = 1,

    /// <summary>Docente o investigador perteneciente a la institución.</summary>
    Docente = 2,

    /// <summary>Personal administrativo o de apoyo de la institución.</summary>
    Administrativo = 3,

    /// <summary>Visitante o usuario externo con acceso limitado.</summary>
    Externo = 4
}
