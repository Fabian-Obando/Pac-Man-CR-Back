namespace PacMan.API.DTOs
{
    public class ConfiguracionUsuarioCrearDTO
        {
            public int UsuarioId { get; set; }
            public int VolumenMusica { get; set; }
            public int VolumenEfectos { get; set; }
            public string Idioma { get; set; } = string.Empty;
            public bool Notificaciones { get; set; }
        }
}
