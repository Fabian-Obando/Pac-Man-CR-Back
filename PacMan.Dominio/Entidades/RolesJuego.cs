using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class RolesJuego
{
    public int RolId { get; set; }

    public string NombreRol { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual ICollection<ParticipantesPartidum> ParticipantesPartida { get; set; } = new List<ParticipantesPartidum>();

    public virtual ICollection<ResultadoPartidum> ResultadoPartida { get; set; } = new List<ResultadoPartidum>();
}
