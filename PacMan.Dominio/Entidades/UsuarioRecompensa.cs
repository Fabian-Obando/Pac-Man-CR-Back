using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class UsuarioRecompensa
{
    public int UsuarioRecompensaId { get; set; }

    public int UsuarioId { get; set; }

    public int RecompensaId { get; set; }

    public DateTime FechaObtencion { get; set; }

    public virtual Recompensa Recompensa { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
