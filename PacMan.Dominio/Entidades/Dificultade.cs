using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class Dificultade
{
    public int DificultadId { get; set; }

    public string NombreDificultad { get; set; } = null!;

    public decimal MultiplicadorOro { get; set; }

    public int VelocidadBots { get; set; }

    public virtual ICollection<Partida> Partida { get; set; } = new List<Partida>();
}
