using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class ConfiguracionUsuario
{
    public int ConfiguracionId { get; set; }

    public int UsuarioId { get; set; }

    public int VolumenMusica { get; set; }

    public int VolumenEfectos { get; set; }

    public string Idioma { get; set; } = null!;

    public bool Notificaciones { get; set; }

    public virtual Usuario Usuario { get; set; } = null!;
}
