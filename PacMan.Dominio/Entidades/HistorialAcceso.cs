using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class HistorialAcceso
{
    public int AccesoId { get; set; }

    public int UsuarioId { get; set; }

    public DateTime FechaIngreso { get; set; }

    public string? DireccionIp { get; set; }

    public string? Dispositivo { get; set; }

    public string? SistemaOperativo { get; set; }

    public virtual Usuario Usuario { get; set; } = null!;
}
