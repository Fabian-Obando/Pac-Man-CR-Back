using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class ParticipantesPartidum
{
    public int ParticipanteId { get; set; }

    public int PartidaId { get; set; }

    public int? UsuarioId { get; set; }

    public int RolId { get; set; }

    public bool EsBot { get; set; }

    public int PuntosPartida { get; set; }

    public string EstadoJugador { get; set; } = null!;

    public virtual Partida Partida { get; set; } = null!;

    public virtual RolesJuego Rol { get; set; } = null!;

    public virtual Usuario? Usuario { get; set; }
}
