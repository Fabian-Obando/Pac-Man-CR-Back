using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class HistorialFruta
{
    public int HistorialFrutaId { get; set; }

    public int UsuarioId { get; set; }

    public int FrutaId { get; set; }

    public DateTime FechaConsumo { get; set; }

    public virtual FrutasEspeciale Fruta { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
