using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class Recompensa
{
    public int RecompensaId { get; set; }

    public string Nombre { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public int OroOtorgado { get; set; }

    public virtual ICollection<UsuarioRecompensa> UsuarioRecompensas { get; set; } = new List<UsuarioRecompensa>();
}
