using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class ListaEspera
{
    public int EsperaId { get; set; }

    public int UsuarioId { get; set; }

    public DateTime FechaIngreso { get; set; }

    public string EstadoEspera { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
