namespace SIGEBI.Domain.Enums;

/// <summary>
/// Representa los posibles estados de una penalización impuesta a un usuario.
/// </summary>
public enum EstadoPenalizacion
{
    /// <summary>La penalización está vigente y el usuario no puede realizar préstamos.</summary>
    Activa = 1,

    /// <summary>La deuda ha sido saldada y la penalización fue levantada.</summary>
    Pagada = 2,

    /// <summary>La penalización fue condonada por un administrador del sistema.</summary>
    Perdonada = 3,

    /// <summary>La penalización venció sin ser pagada y fue enviada a cobranza.</summary>
    EnCobranza = 4
}
