using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class RankingGlobal
{
    public int RankingId { get; set; }

    public int UsuarioId { get; set; }

    public int Puntos { get; set; }

    public int? PosicionActual { get; set; }

    public DateTime FechaActualizacion { get; set; }
    
    public virtual Usuario Usuario { get; set; } = null!;
}
