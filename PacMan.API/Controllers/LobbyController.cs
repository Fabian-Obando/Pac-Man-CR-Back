using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LobbyController : ControllerBase
    {
        /* =========================================================
           CONTEXTO
        ========================================================= */

        private readonly VentasContext _context;


        /* =========================================================
           CONSTRUCTOR
        ========================================================= */

        public LobbyController(
            VentasContext context
        )
        {
            _context = context;
        }


        /* =========================================================
           OBTENER LOBBY

           IMPORTANTE:
           Ahora permite consultar tanto:

           - Pendiente
           - Jugando

           Esto evita perder PartidaId cuando el creador
           inicia la partida.
        ========================================================= */

        [HttpGet("{salaId:int}")]
        public async Task<ActionResult<LobbyRespuestaDTO>>
            ObtenerLobby(
                int salaId
            )
        {
            var sala =
                await _context.Salas
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        x =>
                            x.SalaId == salaId
                    );


            if (sala == null)
            {
                return NotFound(
                    "Sala no encontrada."
                );
            }


            /* -----------------------------------------------------
               Buscar la partida activa de la sala.

               Pendiente = Lobby
               Jugando   = Partida iniciada
            ----------------------------------------------------- */

            var partida =
                await _context.Partidas

                    .AsNoTracking()

                    .Include(x => x.Mapa)

                    .Include(x => x.Dificultad)

                    .Include(x => x.ParticipantesPartida)
                        .ThenInclude(x => x.Usuario)

                    .Include(x => x.ParticipantesPartida)
                        .ThenInclude(x => x.Rol)

                    .Where(
                        x =>
                            x.SalaId == salaId
                            &&
                            (
                                x.EstadoPartida == "Pendiente"
                                ||
                                x.EstadoPartida == "Jugando"
                                ||
                                x.EstadoPartida == "EnCurso"
                            )
                    )

                    .OrderByDescending(
                        x => x.PartidaId
                    )

                    .FirstOrDefaultAsync();


            /* -----------------------------------------------------
               La sala existe pero todavía no tiene lobby
            ----------------------------------------------------- */

            if (partida == null)
            {
                return Ok(
                    new LobbyRespuestaDTO
                    {
                        SalaId =
                            sala.SalaId,

                        PartidaId =
                            null,

                        CodigoSala =
                            sala.CodigoSala,

                        JugadorCreadorId =
                            sala.JugadorCreadorId,

                        EstadoSala =
                            sala.EstadoSala,

                        EstadoPartida =
                            string.Empty,

                        JugadoresActuales =
                            sala.JugadoresActuales,

                        MaxJugadores =
                            sala.MaxJugadores,

                        MapaId =
                            null,

                        NombreMapa =
                            string.Empty,

                        DificultadId =
                            null,

                        NombreDificultad =
                            string.Empty,

                        TodosListos =
                            false,

                        Jugadores =
                            new List<JugadorLobbyRespuestaDTO>()
                    }
                );
            }


            return Ok(
                ConstruirRespuesta(
                    sala,
                    partida
                )
            );
        }


        /* =========================================================
           INICIALIZAR LOBBY
        ========================================================= */

        [HttpPost("{salaId:int}/Inicializar")]
        public async Task<ActionResult<LobbyRespuestaDTO>>
            InicializarLobby(
                int salaId,
                LobbyInicializarDTO request
            )
        {
            /* -----------------------------------------------------
               Sala
            ----------------------------------------------------- */

            var sala =
                await _context.Salas
                    .FirstOrDefaultAsync(
                        x =>
                            x.SalaId == salaId
                    );


            if (sala == null)
            {
                return NotFound(
                    "Sala no encontrada."
                );
            }


            /* -----------------------------------------------------
               Validar usuario
            ----------------------------------------------------- */

            var usuario =
                await _context.Usuarios
                    .FirstOrDefaultAsync(
                        x =>
                            x.UsuarioId ==
                            request.UsuarioId
                            &&
                            x.EstadoCuenta == "Activo"
                    );


            if (usuario == null)
            {
                return BadRequest(
                    "El usuario no existe o no está activo."
                );
            }


            /* -----------------------------------------------------
               Si ya existe una partida activa, reutilizarla.

               Esto evita crear múltiples partidas para una
               misma sala.
            ----------------------------------------------------- */

            var existente =
                await _context.Partidas
                    .FirstOrDefaultAsync(
                        x =>
                            x.SalaId == salaId
                            &&
                            (
                                x.EstadoPartida == "Pendiente"
                                ||
                                x.EstadoPartida == "Jugando"
                                ||
                                x.EstadoPartida == "EnCurso"
                            )
                    );


            if (existente != null)
            {
                return await ObtenerLobby(
                    salaId
                );
            }


            /* -----------------------------------------------------
               Validar mapa
            ----------------------------------------------------- */

            int mapaId =
                request.MapaId ?? 1;


            bool mapaExiste =
                await _context.Mapas
                    .AnyAsync(
                        x =>
                            x.MapaId == mapaId
                    );


            if (!mapaExiste)
            {
                var primerMapa =
                    await _context.Mapas
                        .OrderBy(x => x.MapaId)
                        .Select(x => x.MapaId)
                        .FirstOrDefaultAsync();


                if (primerMapa <= 0)
                {
                    return BadRequest(
                        "No existen mapas disponibles."
                    );
                }


                mapaId =
                    primerMapa;
            }


            /* -----------------------------------------------------
               Validar dificultad
            ----------------------------------------------------- */

            int dificultadId =
                request.DificultadId ?? 1;


            bool dificultadExiste =
                await _context.Dificultades
                    .AnyAsync(
                        x =>
                            x.DificultadId ==
                            dificultadId
                    );


            if (!dificultadExiste)
            {
                var primeraDificultad =
                    await _context.Dificultades
                        .OrderBy(
                            x => x.DificultadId
                        )
                        .Select(
                            x => x.DificultadId
                        )
                        .FirstOrDefaultAsync();


                if (
                    primeraDificultad <= 0
                )
                {
                    return BadRequest(
                        "No existen dificultades disponibles."
                    );
                }


                dificultadId =
                    primeraDificultad;
            }


            /* -----------------------------------------------------
               Crear partida/lobby
            ----------------------------------------------------- */

            var partida =
                new Partida
                {
                    SalaId =
                        sala.SalaId,

                    MapaId =
                        mapaId,

                    DificultadId =
                        dificultadId,

                    FechaInicio =
                        null,

                    FechaFin =
                        null,

                    EstadoPartida =
                        "Pendiente",

                    GanadorId =
                        null
                };


            _context.Partidas.Add(
                partida
            );


            await _context.SaveChangesAsync();


            /* -----------------------------------------------------
               Agregar creador
            ----------------------------------------------------- */

            var participante =
                new ParticipantesPartidum
                {
                    PartidaId =
                        partida.PartidaId,

                    UsuarioId =
                        request.UsuarioId,

                    RolId =
                        1,

                    EsBot =
                        false,

                    PuntosPartida =
                        0,

                    EstadoJugador =
                        "Seleccionando"
                };


            _context.ParticipantesPartida.Add(
                participante
            );


            sala.JugadoresActuales =
                1;

            sala.EstadoSala =
                "Esperando";


            await _context.SaveChangesAsync();


            return await ObtenerLobby(
                salaId
            );
        }


        /* =========================================================
           UNIRSE AL LOBBY
        ========================================================= */

        [HttpPost("{salaId:int}/Unirse")]
        public async Task<ActionResult<LobbyRespuestaDTO>>
            UnirseLobby(
                int salaId,
                LobbyUnirseDTO request
            )
        {
            var sala =
                await _context.Salas
                    .FirstOrDefaultAsync(
                        x =>
                            x.SalaId == salaId
                    );


            if (sala == null)
            {
                return NotFound(
                    "Sala no encontrada."
                );
            }


            /* -----------------------------------------------------
               Solamente se puede entrar mientras está esperando.
            ----------------------------------------------------- */

            var partida =
                await _context.Partidas
                    .Include(
                        x =>
                            x.ParticipantesPartida
                    )
                    .FirstOrDefaultAsync(
                        x =>
                            x.SalaId == salaId
                            &&
                            x.EstadoPartida ==
                            "Pendiente"
                    );


            if (partida == null)
            {
                return BadRequest(
                    "El lobby ya no está disponible."
                );
            }


            /* -----------------------------------------------------
               Usuario
            ----------------------------------------------------- */

            bool usuarioExiste =
                await _context.Usuarios
                    .AnyAsync(
                        x =>
                            x.UsuarioId ==
                            request.UsuarioId
                            &&
                            x.EstadoCuenta ==
                            "Activo"
                    );


            if (!usuarioExiste)
            {
                return BadRequest(
                    "El usuario no existe o no está activo."
                );
            }


            /* -----------------------------------------------------
               Ya está dentro
            ----------------------------------------------------- */

            bool yaExiste =
                partida.ParticipantesPartida
                    .Any(
                        x =>
                            x.UsuarioId ==
                            request.UsuarioId
                    );


            if (yaExiste)
            {
                return await ObtenerLobby(
                    salaId
                );
            }


            /* -----------------------------------------------------
               Capacidad real según participantes
            ----------------------------------------------------- */

            if (
                partida.ParticipantesPartida.Count
                >=
                sala.MaxJugadores
            )
            {
                return BadRequest(
                    "La sala está llena."
                );
            }


            /* -----------------------------------------------------
               Elegir un rol disponible automáticamente
            ----------------------------------------------------- */

            int rolInicial =
                ObtenerRolDisponible(
                    partida.ParticipantesPartida
                );


            if (rolInicial <= 0)
            {
                return BadRequest(
                    "No existen roles disponibles."
                );
            }


            var participante =
                new ParticipantesPartidum
                {
                    PartidaId =
                        partida.PartidaId,

                    UsuarioId =
                        request.UsuarioId,

                    RolId =
                        rolInicial,

                    EsBot =
                        false,

                    PuntosPartida =
                        0,

                    EstadoJugador =
                        "Seleccionando"
                };


            _context.ParticipantesPartida.Add(
                participante
            );


            sala.JugadoresActuales =
                partida.ParticipantesPartida.Count
                +
                1;


            await _context.SaveChangesAsync();


            return await ObtenerLobby(
                salaId
            );
        }


        /* =========================================================
           AGREGAR BOT
        ========================================================= */

        [HttpPost("{salaId:int}/AgregarBot")]
        public async Task<ActionResult<LobbyRespuestaDTO>>
            AgregarBot(
                int salaId,
                LobbyAgregarBotDTO request
            )
        {
            var sala =
                await _context.Salas
                    .FirstOrDefaultAsync(
                        x =>
                            x.SalaId == salaId
                    );


            if (sala == null)
            {
                return NotFound(
                    "Sala no encontrada."
                );
            }


            /* -----------------------------------------------------
               Solo creador
            ----------------------------------------------------- */

            if (
                sala.JugadorCreadorId !=
                request.UsuarioCreadorId
            )
            {
                return BadRequest(
                    "Solo el creador puede agregar bots."
                );
            }


            /* -----------------------------------------------------
               Partida
            ----------------------------------------------------- */

            var partida =
                await _context.Partidas

                    .Include(
                        x =>
                            x.ParticipantesPartida
                    )

                    .FirstOrDefaultAsync(
                        x =>
                            x.SalaId == salaId
                            &&
                            x.EstadoPartida ==
                            "Pendiente"
                    );


            if (partida == null)
            {
                return BadRequest(
                    "No existe un lobby disponible."
                );
            }


            if (
                partida.ParticipantesPartida.Count
                >=
                sala.MaxJugadores
            )
            {
                return BadRequest(
                    "La sala está llena."
                );
            }


            /* -----------------------------------------------------
               Rol solicitado o automático
            ----------------------------------------------------- */

            int rolDisponible;


            if (
                request.RolId >= 1 &&
                request.RolId <= 3
            )
            {
                if (
                    !RolDisponible(
                        partida.ParticipantesPartida,
                        request.RolId
                    )
                )
                {
                    return BadRequest(
                        "Ese rol ya alcanzó su máximo."
                    );
                }


                rolDisponible =
                    request.RolId;
            }

            else
            {
                rolDisponible =
                    ObtenerRolDisponible(
                        partida.ParticipantesPartida
                    );
            }


            if (rolDisponible <= 0)
            {
                return BadRequest(
                    "Todos los roles ya están ocupados."
                );
            }


            /* -----------------------------------------------------
               Crear bot
            ----------------------------------------------------- */

            var bot =
                new ParticipantesPartidum
                {
                    PartidaId =
                        partida.PartidaId,

                    UsuarioId =
                        null,

                    RolId =
                        rolDisponible,

                    EsBot =
                        true,

                    PuntosPartida =
                        0,

                    EstadoJugador =
                        "Listo"
                };


            _context.ParticipantesPartida.Add(
                bot
            );


            sala.JugadoresActuales =
                partida.ParticipantesPartida.Count
                +
                1;


            await _context.SaveChangesAsync();


            return await ObtenerLobby(
                salaId
            );
        }


        /* =========================================================
           CAMBIAR ROL
        ========================================================= */

        [HttpPut("{salaId:int}/Rol")]
        public async Task<ActionResult<LobbyRespuestaDTO>>
            CambiarRol(
                int salaId,
                LobbyCambiarRolDTO request
            )
        {
            if (
                request.RolId < 1 ||
                request.RolId > 3
            )
            {
                return BadRequest(
                    "Rol inválido."
                );
            }


            var partida =
                await _context.Partidas

                    .Include(
                        x =>
                            x.ParticipantesPartida
                    )

                    .FirstOrDefaultAsync(
                        x =>
                            x.SalaId == salaId
                            &&
                            x.EstadoPartida ==
                            "Pendiente"
                    );


            if (partida == null)
            {
                return BadRequest(
                    "El lobby no está disponible."
                );
            }


            var jugador =
                partida.ParticipantesPartida
                    .FirstOrDefault(
                        x =>
                            x.UsuarioId ==
                            request.UsuarioId
                            &&
                            !x.EsBot
                    );


            if (jugador == null)
            {
                return NotFound(
                    "Jugador no encontrado."
                );
            }


            /* -----------------------------------------------------
               Si ya tiene ese rol no hacer nada
            ----------------------------------------------------- */

            if (
                jugador.RolId ==
                request.RolId
            )
            {
                return await ObtenerLobby(
                    salaId
                );
            }


            /* -----------------------------------------------------
               Validar cupo del nuevo rol
            ----------------------------------------------------- */

            var otros =
                partida.ParticipantesPartida
                    .Where(
                        x =>
                            x.ParticipanteId !=
                            jugador.ParticipanteId
                    )
                    .ToList();


            if (
                !RolDisponible(
                    otros,
                    request.RolId
                )
            )
            {
                return request.RolId switch
                {
                    1 =>
                        BadRequest(
                            "Ya existen dos Pac-Man."
                        ),

                    2 =>
                        BadRequest(
                            "Ya existe un Fantasma."
                        ),

                    3 =>
                        BadRequest(
                            "Ya existe un Monstruo."
                        ),

                    _ =>
                        BadRequest(
                            "Rol no disponible."
                        )
                };
            }


            /* -----------------------------------------------------
               Cambiar rol

               Al cambiar personaje vuelve a Seleccionando,
               obligándolo a confirmar otra vez.
            ----------------------------------------------------- */

            jugador.RolId =
                request.RolId;

            jugador.EstadoJugador =
                "Seleccionando";


            await _context.SaveChangesAsync();


            return await ObtenerLobby(
                salaId
            );
        }


        /* =========================================================
           CAMBIAR ESTADO LISTO / SELECCIONANDO
        ========================================================= */

        [HttpPut("{salaId:int}/Estado")]
        public async Task<ActionResult<LobbyRespuestaDTO>>
            CambiarEstado(
                int salaId,
                LobbyCambiarEstadoDTO request
            )
        {
            var partida =
                await _context.Partidas

                    .FirstOrDefaultAsync(
                        x =>
                            x.SalaId == salaId
                            &&
                            x.EstadoPartida ==
                            "Pendiente"
                    );


            if (partida == null)
            {
                return BadRequest(
                    "El lobby ya no está disponible."
                );
            }


            var jugador =
                await _context.ParticipantesPartida
                    .FirstOrDefaultAsync(
                        x =>
                            x.PartidaId ==
                            partida.PartidaId
                            &&
                            x.UsuarioId ==
                            request.UsuarioId
                            &&
                            !x.EsBot
                    );


            if (jugador == null)
            {
                return NotFound(
                    "Jugador no encontrado."
                );
            }


            string estado =
                (
                    request.EstadoJugador
                    ??
                    string.Empty
                )
                .Trim();


            if (
                !estado.Equals(
                    "Listo",
                    StringComparison.OrdinalIgnoreCase
                )
                &&
                !estado.Equals(
                    "Seleccionando",
                    StringComparison.OrdinalIgnoreCase
                )
            )
            {
                return BadRequest(
                    "Estado del jugador inválido."
                );
            }


            jugador.EstadoJugador =
                estado.Equals(
                    "Listo",
                    StringComparison.OrdinalIgnoreCase
                )
                    ? "Listo"
                    : "Seleccionando";


            await _context.SaveChangesAsync();


            return await ObtenerLobby(
                salaId
            );
        }


        /* =========================================================
           INICIAR PARTIDA

           ESTE ERA UNO DE LOS PUNTOS DEL ERROR.
        ========================================================= */

        [HttpPost("{salaId:int}/Iniciar")]
        public async Task<ActionResult<LobbyRespuestaDTO>>
            IniciarPartida(
                int salaId,
                LobbyIniciarPartidaDTO request
            )
        {
            /* -----------------------------------------------------
               Sala
            ----------------------------------------------------- */

            var sala =
                await _context.Salas
                    .FirstOrDefaultAsync(
                        x =>
                            x.SalaId == salaId
                    );


            if (sala == null)
            {
                return NotFound(
                    "Sala no encontrada."
                );
            }


            /* -----------------------------------------------------
               Creador
            ----------------------------------------------------- */

            if (
                sala.JugadorCreadorId !=
                request.UsuarioCreadorId
            )
            {
                return BadRequest(
                    "Solo el creador puede iniciar la partida."
                );
            }


            /* -----------------------------------------------------
               Partida pendiente
            ----------------------------------------------------- */

            var partida =
                await _context.Partidas

                    .Include(
                        x =>
                            x.ParticipantesPartida
                    )

                    .FirstOrDefaultAsync(
                        x =>
                            x.SalaId == salaId
                            &&
                            x.EstadoPartida ==
                            "Pendiente"
                    );


            /*
             * Si ya fue iniciada desde otro intento,
             * devolver la partida Jugando.
             */
            if (partida == null)
            {
                var yaIniciada =
                    await _context.Partidas

                        .Include(x => x.Mapa)

                        .Include(x => x.Dificultad)

                        .Include(x => x.ParticipantesPartida)
                            .ThenInclude(x => x.Usuario)

                        .Include(x => x.ParticipantesPartida)
                            .ThenInclude(x => x.Rol)

                        .Where(
                            x =>
                                x.SalaId == salaId
                                &&
                                (
                                    x.EstadoPartida ==
                                    "Jugando"
                                    ||
                                    x.EstadoPartida ==
                                    "EnCurso"
                                )
                        )

                        .OrderByDescending(
                            x => x.PartidaId
                        )

                        .FirstOrDefaultAsync();


                if (yaIniciada != null)
                {
                    return Ok(
                        ConstruirRespuesta(
                            sala,
                            yaIniciada
                        )
                    );
                }


                return BadRequest(
                    "No existe un lobby activo."
                );
            }


            /* -----------------------------------------------------
               Exactamente 4 participantes
            ----------------------------------------------------- */

            if (
                partida.ParticipantesPartida.Count
                !=
                4
            )
            {
                return BadRequest(
                    "Se requieren exactamente 4 participantes."
                );
            }


            /* -----------------------------------------------------
               Distribución de personajes
            ----------------------------------------------------- */

            int pacman =
                partida.ParticipantesPartida
                    .Count(
                        x =>
                            x.RolId == 1
                    );


            int fantasma =
                partida.ParticipantesPartida
                    .Count(
                        x =>
                            x.RolId == 2
                    );


            int monstruo =
                partida.ParticipantesPartida
                    .Count(
                        x =>
                            x.RolId == 3
                    );


            if (pacman != 2)
            {
                return BadRequest(
                    "Debe haber exactamente 2 Pac-Man."
                );
            }


            if (fantasma != 1)
            {
                return BadRequest(
                    "Debe haber exactamente 1 Fantasma."
                );
            }


            if (monstruo != 1)
            {
                return BadRequest(
                    "Debe haber exactamente 1 Monstruo."
                );
            }


            /* -----------------------------------------------------
               Todos listos
            ----------------------------------------------------- */

            bool todosListos =
                partida.ParticipantesPartida
                    .All(
                        x =>
                            x.EsBot
                            ||
                            x.EstadoJugador ==
                            "Listo"
                    );


            if (!todosListos)
            {
                return BadRequest(
                    "Todos los participantes deben estar listos."
                );
            }


            /* -----------------------------------------------------
               INICIAR

               Mantenemos el mismo PartidaId.
            ----------------------------------------------------- */

            partida.EstadoPartida =
                "Jugando";

            partida.FechaInicio =
                DateTime.Now;

            partida.FechaFin =
                null;

            partida.GanadorId =
                null;


            sala.EstadoSala =
                "Jugando";

            sala.JugadoresActuales =
                partida.ParticipantesPartida.Count;


            await _context.SaveChangesAsync();


            /* -----------------------------------------------------
               IMPORTANTE

               Ya NO perdemos PartidaId porque ObtenerLobby
               ahora también busca EstadoPartida = Jugando.
            ----------------------------------------------------- */

            return await ObtenerLobby(
                salaId
            );
        }


        /* =========================================================
           SALIR DEL LOBBY
        ========================================================= */

        [HttpDelete("{salaId:int}/Salir/{usuarioId:int}")]
        public async Task<ActionResult<LobbyRespuestaDTO>>
            SalirLobby(
                int salaId,
                int usuarioId
            )
        {
            var sala =
                await _context.Salas
                    .FirstOrDefaultAsync(
                        x =>
                            x.SalaId == salaId
                    );


            if (sala == null)
            {
                return NotFound(
                    "Sala no encontrada."
                );
            }


            var partida =
                await _context.Partidas

                    .Include(
                        x =>
                            x.ParticipantesPartida
                    )

                    .Where(
                        x =>
                            x.SalaId == salaId
                            &&
                            (
                                x.EstadoPartida ==
                                "Pendiente"
                                ||
                                x.EstadoPartida ==
                                "Jugando"
                                ||
                                x.EstadoPartida ==
                                "EnCurso"
                            )
                    )

                    .OrderByDescending(
                        x => x.PartidaId
                    )

                    .FirstOrDefaultAsync();


            if (partida == null)
            {
                return BadRequest(
                    "No existe una partida activa en esta sala."
                );
            }


            /* -----------------------------------------------------
               CREADOR

               Si sale el creador antes de iniciar,
               cerramos la sala completa.
            ----------------------------------------------------- */

            if (
                usuarioId ==
                sala.JugadorCreadorId
                &&
                partida.EstadoPartida ==
                "Pendiente"
            )
            {
                _context.ParticipantesPartida.RemoveRange(
                    partida.ParticipantesPartida
                );


                sala.JugadoresActuales =
                    0;

                sala.EstadoSala =
                    "Cerrada";

                partida.EstadoPartida =
                    "Cancelada";

                partida.FechaFin =
                    DateTime.Now;


                await _context.SaveChangesAsync();


                return Ok(
                    new LobbyRespuestaDTO
                    {
                        SalaId =
                            sala.SalaId,

                        PartidaId =
                            partida.PartidaId,

                        CodigoSala =
                            sala.CodigoSala,

                        JugadorCreadorId =
                            sala.JugadorCreadorId,

                        EstadoSala =
                            sala.EstadoSala,

                        EstadoPartida =
                            partida.EstadoPartida,

                        JugadoresActuales =
                            0,

                        MaxJugadores =
                            sala.MaxJugadores,

                        Jugadores =
                            new List<JugadorLobbyRespuestaDTO>()
                    }
                );
            }


            /* -----------------------------------------------------
               INVITADO
            ----------------------------------------------------- */

            var participante =
                partida.ParticipantesPartida
                    .FirstOrDefault(
                        x =>
                            x.UsuarioId ==
                            usuarioId
                    );


            if (participante != null)
            {
                _context.ParticipantesPartida.Remove(
                    participante
                );


                sala.JugadoresActuales =
                    Math.Max(
                        0,
                        partida.ParticipantesPartida.Count
                        -
                        1
                    );
            }


            await _context.SaveChangesAsync();


            return await ObtenerLobby(
                salaId
            );
        }


        /* =========================================================
           CONSTRUIR RESPUESTA DEL LOBBY
        ========================================================= */

        private static LobbyRespuestaDTO ConstruirRespuesta(
            Sala sala,
            Partida partida
        )
        {
            var jugadores =
                partida.ParticipantesPartida

                    .OrderBy(
                        x =>
                            x.ParticipanteId
                    )

                    .Select(
                        x =>
                            new JugadorLobbyRespuestaDTO
                            {
                                ParticipanteId =
                                    x.ParticipanteId,

                                UsuarioId =
                                    x.UsuarioId,

                                NombreUsuario =
                                    x.EsBot
                                        ? "BOT"
                                        : (
                                            x.Usuario?.NombreUsuario
                                            ??
                                            "Jugador"
                                        ),

                                RolId =
                                    x.RolId,

                                NombreRol =
                                    x.Rol?.NombreRol
                                    ??
                                    ObtenerNombreRol(
                                        x.RolId
                                    ),

                                EsBot =
                                    x.EsBot,

                                EstadoJugador =
                                    x.EstadoJugador,

                                PuntosPartida =
                                    x.PuntosPartida,

                                EsCreador =
                                    x.UsuarioId.HasValue
                                    &&
                                    x.UsuarioId.Value ==
                                    sala.JugadorCreadorId
                            }
                    )

                    .ToList();


            bool todosListos =
                jugadores.Count > 0
                &&
                jugadores.All(
                    x =>
                        x.EsBot
                        ||
                        x.EstadoJugador ==
                        "Listo"
                );


            return new LobbyRespuestaDTO
            {
                SalaId =
                    sala.SalaId,

                /* ---------------------------------------------
                   ESTE VALOR ES FUNDAMENTAL
                --------------------------------------------- */

                PartidaId =
                    partida.PartidaId,

                CodigoSala =
                    sala.CodigoSala,

                JugadorCreadorId =
                    sala.JugadorCreadorId,

                EstadoSala =
                    sala.EstadoSala,

                EstadoPartida =
                    partida.EstadoPartida,

                JugadoresActuales =
                    jugadores.Count,

                MaxJugadores =
                    sala.MaxJugadores,

                MapaId =
                    partida.MapaId,

                NombreMapa =
                    partida.Mapa?.NombreMapa
                    ??
                    string.Empty,

                DificultadId =
                    partida.DificultadId,

                NombreDificultad =
                    partida.Dificultad?.NombreDificultad
                    ??
                    string.Empty,

                TodosListos =
                    todosListos,

                Jugadores =
                    jugadores
            };
        }


        /* =========================================================
           OBTENER ROL DISPONIBLE
        ========================================================= */

        private static int ObtenerRolDisponible(
            IEnumerable<ParticipantesPartidum> participantes
        )
        {
            if (
                RolDisponible(
                    participantes,
                    1
                )
            )
            {
                return 1;
            }


            if (
                RolDisponible(
                    participantes,
                    2
                )
            )
            {
                return 2;
            }


            if (
                RolDisponible(
                    participantes,
                    3
                )
            )
            {
                return 3;
            }


            return 0;
        }


        /* =========================================================
           VALIDAR CUPO DEL ROL

           Pac-Man   = 2
           Fantasma  = 1
           Monstruo  = 1
        ========================================================= */

        private static bool RolDisponible(
            IEnumerable<ParticipantesPartidum> participantes,
            int rolId
        )
        {
            int cantidad =
                participantes.Count(
                    x =>
                        x.RolId ==
                        rolId
                );


            return rolId switch
            {
                1 =>
                    cantidad < 2,

                2 =>
                    cantidad < 1,

                3 =>
                    cantidad < 1,

                _ =>
                    false
            };
        }


        /* =========================================================
           NOMBRE DE ROL
        ========================================================= */

        private static string ObtenerNombreRol(
            int rolId
        )
        {
            return rolId switch
            {
                1 =>
                    "Pac-Man",

                2 =>
                    "Fantasma",

                3 =>
                    "Monstruo",

                _ =>
                    "Personaje"
            };
        }
    }
}