using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class UsuarioLogro
{
    public int UsuarioLogroId { get; set; }

    public int UsuarioId { get; set; }

    public int LogroId { get; set; }

    public DateTime FechaDesbloqueo { get; set; }

    public virtual Logro Logro { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
