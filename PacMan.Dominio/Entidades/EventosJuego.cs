using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class EventosJuego
{
    public int EventoId { get; set; }

    public string NombreEvento { get; set; } = null!;

    public string? Descripcion { get; set; }

    public DateTime FechaInicio { get; set; }

    public DateTime FechaFin { get; set; }

    public decimal MultiplicadorOro { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<UsuarioEvento> UsuarioEventos { get; set; } = new List<UsuarioEvento>();
}
