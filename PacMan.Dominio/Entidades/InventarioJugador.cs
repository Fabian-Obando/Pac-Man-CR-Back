using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class InventarioJugador
{
    public int InventarioId { get; set; }

    public int UsuarioId { get; set; }

    public string TipoObjeto { get; set; } = null!;

    public string NombreObjeto { get; set; } = null!;

    public int Cantidad { get; set; }

    public DateTime FechaObtencion { get; set; }

    public virtual Usuario Usuario { get; set; } = null!;
}
