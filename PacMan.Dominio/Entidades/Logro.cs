using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class Logro
{
    public int LogroId { get; set; }

    public string NombreLogro { get; set; } = null!;

    public string Descripcion { get; set; } = null!;

    public int RecompensaOro { get; set; }

    public virtual ICollection<UsuarioLogro> UsuarioLogros { get; set; } = new List<UsuarioLogro>();
}
