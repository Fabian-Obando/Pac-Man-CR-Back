using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class TransaccionesOro
{
    public int TransaccionId { get; set; }

    public int UsuarioId { get; set; }

    public int Cantidad { get; set; }

    public string TipoMovimiento { get; set; } = null!;

    public string? Descripcion { get; set; }

    public DateTime FechaMovimiento { get; set; }

    public virtual Usuario Usuario { get; set; } = null!;
}
