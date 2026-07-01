using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class UsuarioEvento
{
    public int UsuarioEventoId { get; set; }

    public int UsuarioId { get; set; }

    public int EventoId { get; set; }

    public DateTime FechaParticipacion { get; set; }

    public bool RecompensaReclamada { get; set; }

    public virtual EventosJuego Evento { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
