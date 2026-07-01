using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class Skin
{
    public int SkinId { get; set; }

    public string NombreSkin { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string TipoPersonaje { get; set; } = null!;

    public int PrecioOro { get; set; }

    public bool Activa { get; set; }

    public virtual ICollection<UsuarioSkin> UsuarioSkins { get; set; } = new List<UsuarioSkin>();
}
