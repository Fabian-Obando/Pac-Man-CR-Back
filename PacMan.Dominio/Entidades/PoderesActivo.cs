using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class PoderesActivo
{
    public int PoderActivoId { get; set; }

    public int UsuarioId { get; set; }

    public int FrutaId { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    public bool Activo { get; set; }

    public virtual FrutasEspeciale Fruta { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
