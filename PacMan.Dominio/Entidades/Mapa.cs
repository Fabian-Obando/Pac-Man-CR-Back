using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class Mapa
{
    public int MapaId { get; set; }

    public string NombreMapa { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int NivelComplejidad { get; set; }

    public virtual ICollection<Partida> Partida { get; set; } = new List<Partida>();
}
