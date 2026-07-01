using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class Sala
{
    public int SalaId { get; set; }

    public string CodigoSala { get; set; } = null!;

    public int JugadorCreadorId { get; set; }

    public string EstadoSala { get; set; } = null!;

    public int JugadoresActuales { get; set; }

    public int MaxJugadores { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual Usuario JugadorCreador { get; set; } = null!;

    public virtual ICollection<Partida> Partida { get; set; } = new List<Partida>();
}
