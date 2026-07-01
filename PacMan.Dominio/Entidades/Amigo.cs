using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class Amigo
{
    public int AmigoId { get; set; }

    public int UsuarioId { get; set; }

    public int UsuarioAmigoId { get; set; }

    public DateTime FechaAgregado { get; set; }

    public string EstadoAmistad { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;

    public virtual Usuario UsuarioAmigo { get; set; } = null!;
}
