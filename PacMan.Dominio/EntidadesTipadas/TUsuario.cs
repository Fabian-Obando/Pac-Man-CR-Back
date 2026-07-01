using System;

namespace PacMan.Dominio.EntidadesTipadas
{
    public class TUsuario
    {
        public int UsuarioId { get; set; }

        public string NombreUsuario { get; set; } = string.Empty;

        public string Correo { get; set; } = string.Empty;

        public string ContrasenaHash { get; set; } = string.Empty;

        public string? FotoPerfil { get; set; }

        public int Nivel { get; set; }

        public int OroActual { get; set; }

        public string EstadoCuenta { get; set; } = string.Empty;

        public DateTime FechaRegistro { get; set; }

        public DateTime? UltimoAcceso { get; set; }
    }
}
