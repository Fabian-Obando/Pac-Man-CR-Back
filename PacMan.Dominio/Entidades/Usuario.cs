using System;
using System.Collections.Generic;

namespace PacMan.Dominio.Entidades;

public partial class Usuario
{
    public int UsuarioId { get; set; }

    public string NombreUsuario { get; set; } = null!;

    public string Correo { get; set; } = null!;

    public string ContrasenaHash { get; set; } = null!;

    public string? FotoPerfil { get; set; }

    public int Nivel { get; set; }

    public int OroActual { get; set; }

    public string EstadoCuenta { get; set; } = null!;

    public DateTime FechaRegistro { get; set; }

    public DateTime? UltimoAcceso { get; set; }

    public virtual ICollection<Amigo> AmigoUsuarioAmigos { get; set; } = new List<Amigo>();

    public virtual ICollection<Amigo> AmigoUsuarios { get; set; } = new List<Amigo>();

    public virtual ConfiguracionUsuario? ConfiguracionUsuario { get; set; }

    public virtual EstadisticasJugador? EstadisticasJugador { get; set; }

    public virtual ICollection<HistorialAcceso> HistorialAccesos { get; set; } = new List<HistorialAcceso>();

    public virtual ICollection<HistorialFruta> HistorialFruta { get; set; } = new List<HistorialFruta>();

    public virtual ICollection<InventarioJugador> InventarioJugadors { get; set; } = new List<InventarioJugador>();

    public virtual ICollection<ListaEspera> ListaEsperas { get; set; } = new List<ListaEspera>();

    public virtual ICollection<Notificacione> Notificaciones { get; set; } = new List<Notificacione>();

    public virtual ICollection<ParticipantesPartidum> ParticipantesPartida { get; set; } = new List<ParticipantesPartidum>();

    public virtual ICollection<Partida> Partida { get; set; } = new List<Partida>();

    public virtual ICollection<PoderesActivo> PoderesActivos { get; set; } = new List<PoderesActivo>();

    public virtual ICollection<RankingGlobal> RankingGlobals { get; set; } = new List<RankingGlobal>();

    public virtual ICollection<ReportesJugador> ReportesJugadorUsuarioReporta { get; set; } = new List<ReportesJugador>();

    public virtual ICollection<ReportesJugador> ReportesJugadorUsuarioReportados { get; set; } = new List<ReportesJugador>();

    public virtual ICollection<ResultadoPartidum> ResultadoPartida { get; set; } = new List<ResultadoPartidum>();

    public virtual ICollection<Sala> Salas { get; set; } = new List<Sala>();

    public virtual ICollection<TransaccionesOro> TransaccionesOros { get; set; } = new List<TransaccionesOro>();

    public virtual ICollection<UsuarioEvento> UsuarioEventos { get; set; } = new List<UsuarioEvento>();

    public virtual ICollection<UsuarioLogro> UsuarioLogros { get; set; } = new List<UsuarioLogro>();

    public virtual ICollection<UsuarioRecompensa> UsuarioRecompensas { get; set; } = new List<UsuarioRecompensa>();

    public virtual ICollection<UsuarioSkin> UsuarioSkins { get; set; } = new List<UsuarioSkin>();
}
