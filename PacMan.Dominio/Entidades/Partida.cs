using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class Partida
{
    public int PartidaId { get; set; }

    public int SalaId { get; set; }

    public int MapaId { get; set; }

    public int DificultadId { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public string EstadoPartida { get; set; } = null!;

    public int? GanadorId { get; set; }

    public virtual Dificultade Dificultad { get; set; } = null!;

    public virtual Usuario? Ganador { get; set; }

    public virtual Mapa Mapa { get; set; } = null!;

    public virtual ICollection<ParticipantesPartidum> ParticipantesPartida { get; set; } = new List<ParticipantesPartidum>();

    public virtual ICollection<ResultadoPartidum> ResultadoPartida { get; set; } = new List<ResultadoPartidum>();

    public virtual Sala Sala { get; set; } = null!;
}
