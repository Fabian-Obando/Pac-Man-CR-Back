using AutoMapper;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;

namespace PacMan.Dominio.DTO
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Amigo, TAmigo>();
            CreateMap<TAmigo, Amigo>();

            CreateMap<ConfiguracionUsuario, TConfiguracionUsuario>();
            CreateMap<TConfiguracionUsuario, ConfiguracionUsuario>();

            CreateMap<Dificultade, TDificultade>();
            CreateMap<TDificultade, Dificultade>();

            CreateMap<EstadisticasJugador, TEstadisticasJugador>();
            CreateMap<TEstadisticasJugador, EstadisticasJugador>();

            CreateMap<EventosJuego, TEventosJuego>();
            CreateMap<TEventosJuego, EventosJuego>();

            CreateMap<FrutasEspeciale, TFrutasEspeciale>();
            CreateMap<TFrutasEspeciale, FrutasEspeciale>();

            CreateMap<HistorialAcceso, THistorialAcceso>();
            CreateMap<THistorialAcceso, HistorialAcceso>();

            CreateMap<HistorialFruta, THistorialFruta>();
            CreateMap<THistorialFruta, HistorialFruta>();

            CreateMap<InventarioJugador, TInventarioJugador>();
            CreateMap<TInventarioJugador, InventarioJugador>();

            CreateMap<ListaEspera, TListaEspera>();
            CreateMap<TListaEspera, ListaEspera>();

            CreateMap<Logro, TLogro>();
            CreateMap<TLogro, Logro>();

            CreateMap<Mapa, TMapa>();
            CreateMap<TMapa, Mapa>();

            CreateMap<Notificacione, TNotificacione>();
            CreateMap<TNotificacione, Notificacione>();

            CreateMap<ParticipantesPartidum, TParticipantesPartidum>();
            CreateMap<TParticipantesPartidum, ParticipantesPartidum>();

            CreateMap<Partida, TPartida>();
            CreateMap<TPartida, Partida>();

            CreateMap<PoderesActivo, TPoderesActivo>();
            CreateMap<TPoderesActivo, PoderesActivo>();

            CreateMap<RankingGlobal, TRankingGlobal>();
            CreateMap<TRankingGlobal, RankingGlobal>();

            CreateMap<Recompensa, TRecompensa>();
            CreateMap<TRecompensa, Recompensa>();

            CreateMap<ReportesJugador, TReportesJugador>();
            CreateMap<TReportesJugador, ReportesJugador>();

            CreateMap<ResultadoPartidum, TResultadoPartidum>();
            CreateMap<TResultadoPartidum, ResultadoPartidum>();

            CreateMap<RolesJuego, TRolesJuego>();
            CreateMap<TRolesJuego, RolesJuego>();

            CreateMap<Sala, TSala>();
            CreateMap<TSala, Sala>();

            CreateMap<Skin, TSkin>();
            CreateMap<TSkin, Skin>();

            CreateMap<TransaccionesOro, TTransaccionesOro>();
            CreateMap<TTransaccionesOro, TransaccionesOro>();

            CreateMap<Usuario, TUsuario>();
            CreateMap<TUsuario, Usuario>();

            CreateMap<UsuarioEvento, TUsuarioEvento>();
            CreateMap<TUsuarioEvento, UsuarioEvento>();

            CreateMap<UsuarioLogro, TUsuarioLogro>();
            CreateMap<TUsuarioLogro, UsuarioLogro>();

            CreateMap<UsuarioRecompensa, TUsuarioRecompensa>();
            CreateMap<TUsuarioRecompensa, UsuarioRecompensa>();

            CreateMap<UsuarioSkin, TUsuarioSkin>();
            CreateMap<TUsuarioSkin, UsuarioSkin>();
        }
    }
}
