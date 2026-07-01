using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class UsuarioSkin
{
    public int UsuarioSkinId { get; set; }

    public int UsuarioId { get; set; }

    public int SkinId { get; set; }

    public bool Equipada { get; set; }

    public DateTime FechaObtencion { get; set; }

    public virtual Skin Skin { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;
}
