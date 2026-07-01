using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class EstadisticasJugador
{
    public int EstadisticaId { get; set; }

    public int UsuarioId { get; set; }

    public int PartidasJugadas { get; set; }

    public int PartidasGanadas { get; set; }

    public int PartidasPerdidas { get; set; }

    public int FrutasConsumidas { get; set; }

    public int OroGanado { get; set; }

    public virtual Usuario Usuario { get; set; } = null!;
}
