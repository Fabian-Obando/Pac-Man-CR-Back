using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class ResultadoPartidum
{
    public int ResultadoId { get; set; }

    public int PartidaId { get; set; }

    public int UsuarioId { get; set; }

    public int RolId { get; set; }

    public int PosicionFinal { get; set; }

    public int PuntosObtenidos { get; set; }

    public int OroGanado { get; set; }

    public DateTime FechaRegistro { get; set; }

    public virtual Partida Partida { get; set; } = null!;

    public virtual RolesJuego Rol { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
