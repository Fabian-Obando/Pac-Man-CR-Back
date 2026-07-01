using System;

namespace PacMan.Dominio.EntidadesTipadas
{
    public class TConfiguracionUsuario
    {
        public int ConfiguracionId { get; set; }

        public int UsuarioId { get; set; }

        public int VolumenMusica { get; set; }

        public int VolumenEfectos { get; set; }

        public string Idioma { get; set; } = string.Empty;

        public bool Notificaciones { get; set; }
    }
}
