using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;
using System.Collections.Concurrent;
using System.Threading;

namespace PacMan.API.Controllers
{
    /// <summary>
    /// Controlador principal de Pac-Man CR.
    ///
    /// El servidor es la autoridad de:
    /// - Movimiento.
    /// - Posiciones.
    /// - Colisiones.
    /// - Puntos.
    /// - Oro.
    /// - Vidas.
    /// - Frutas.
    /// - Poderes.
    /// - Bots.
    /// - Tiempo.
    /// - Resultados.
    /// - Estadísticas.
    /// - Ranking.
    /// - Skins equipadas.
    ///
    /// Esta versión está preparada para varios clientes
    /// consultando la misma partida:
    ///
    /// PC + Android + otros jugadores.
    /// </summary>
    [Route("api/[controller]")]
    [ApiController]
    public class JuegoController : ControllerBase
    {
        private readonly VentasContext _context;

        // =========================================================
        // PARTIDAS ACTIVAS
        // =========================================================

        /// <summary>
        /// Estado vivo de cada partida.
        ///
        /// Key:
        /// PartidaId.
        ///
        /// Value:
        /// EstadoJuegoServidor.
        /// </summary>
        private static readonly ConcurrentDictionary<
            int,
            EstadoJuegoServidor
        > PartidasActivas = new();


        // =========================================================
        // BLOQUEOS DE INICIALIZACIÓN
        // =========================================================

        /// <summary>
        /// Evita que dos dispositivos creen simultáneamente
        /// dos copias diferentes del mismo estado.
        ///
        /// Ejemplo:
        ///
        /// PC entra a partida #10.
        /// Android entra a partida #10.
        ///
        /// Ambos deben terminar utilizando exactamente
        /// el mismo EstadoJuegoServidor.
        /// </summary>
        private static readonly ConcurrentDictionary<
            int,
            SemaphoreSlim
        > BloqueosInicializacion = new();


        public JuegoController(
            VentasContext context
        )
        {
            _context = context;
        }


        // =========================================================
        // GET
        // api/Juego/{partidaId}
        // =========================================================

        /// <summary>
        /// Obtiene o inicializa la partida.
        /// </summary>
        [HttpGet("{partidaId:int}")]
        public async Task<ActionResult<JuegoRespuestaDTO>> ObtenerJuego(
            int partidaId
        )
        {
            var estado =
                await ObtenerOCrearEstado(
                    partidaId
                );

            if (estado == null)
            {
                return NotFound(
                    "La partida no existe."
                );
            }

            /*
             * IMPORTANTE:
             *
             * Toda modificación/lectura compleja del estado
             * compartido ocurre dentro del mismo bloqueo.
             *
             * Esto evita que:
             *
             * - PC lea mientras Android modifica.
             * - HashSet cambie mientras se enumera.
             * - Bots modifiquen mientras otro jugador mueve.
             * - Se produzcan excepciones de colección modificada.
             */
            await estado.BloqueoEstado.WaitAsync();

            try
            {
                ActualizarEstadoGeneral(
                    estado
                );

                ProcesarBots(
                    estado
                );

                return Ok(
                    CrearRespuesta(
                        estado
                    )
                );
            }
            finally
            {
                estado.BloqueoEstado.Release();
            }
        }


        // =========================================================
        // GET
        // api/Juego/{partidaId}/Estado
        // =========================================================

        /// <summary>
        /// Devuelve el estado sincronizado de la partida.
        ///
        /// Este endpoint puede ser consultado periódicamente
        /// por PC y Android.
        /// </summary>
        [HttpGet("{partidaId:int}/Estado")]
        public async Task<ActionResult<JuegoRespuestaDTO>> ObtenerEstado(
            int partidaId
        )
        {
            var estado =
                await ObtenerOCrearEstado(
                    partidaId
                );

            if (estado == null)
            {
                return NotFound(
                    "La partida no existe."
                );
            }

            await estado.BloqueoEstado.WaitAsync();

            try
            {
                ActualizarEstadoGeneral(
                    estado
                );

                ProcesarBots(
                    estado
                );

                return Ok(
                    CrearRespuesta(
                        estado
                    )
                );
            }
            finally
            {
                estado.BloqueoEstado.Release();
            }
        }


        // =========================================================
        // POST
        // api/Juego/Mover
        // =========================================================

        /// <summary>
        /// Procesa un movimiento humano.
        ///
        /// IMPORTANTE:
        ///
        /// Esta versión NO utiliza Task.Delay para controlar
        /// la velocidad.
        ///
        /// Si una solicitud llega demasiado pronto simplemente
        /// se ignora.
        ///
        /// Esto evita crear una cola enorme de peticiones cuando
        /// el usuario mantiene presionado un control en Android.
        /// </summary>
        [HttpPost("Mover")]
        public async Task<ActionResult<MovimientoJuegoRespuestaDTO>> Mover(
            MovimientoJuegoDTO request
        )
        {
            // =====================================================
            // VALIDACIÓN
            // =====================================================

            if (
                request.PartidaId <= 0 ||
                request.ParticipanteId <= 0
            )
            {
                return BadRequest(
                    "Los datos del movimiento no son válidos."
                );
            }

            var estado =
                await ObtenerOCrearEstado(
                    request.PartidaId
                );

            if (estado == null)
            {
                return NotFound(
                    "La partida no existe."
                );
            }


            // =====================================================
            // BLOQUEAR ESTADO
            // =====================================================

            await estado.BloqueoEstado.WaitAsync();

            try
            {
                ActualizarEstadoGeneral(
                    estado
                );


                // =================================================
                // PARTIDA TERMINADA
                // =================================================

                if (estado.PartidaFinalizada)
                {
                    return Ok(
                        new MovimientoJuegoRespuestaDTO
                        {
                            MovimientoRealizado = false,

                            Mensaje =
                                "La partida ya terminó.",

                            Estado =
                                CrearRespuesta(
                                    estado
                                )
                        }
                    );
                }


                // =================================================
                // BUSCAR PARTICIPANTE
                // =================================================

                var jugador =
                    estado.Jugadores
                        .FirstOrDefault(
                            x =>
                                x.ParticipanteId ==
                                request.ParticipanteId
                        );

                if (jugador == null)
                {
                    return NotFound(
                        "El participante no pertenece a la partida."
                    );
                }


                // =================================================
                // SEGURIDAD
                // =================================================

                /*
                 * Un usuario humano solamente puede mover
                 * su propio participante.
                 */
                if (
                    !jugador.EsBot &&
                    jugador.UsuarioId.HasValue &&
                    request.UsuarioId !=
                    jugador.UsuarioId.Value
                )
                {
                    return BadRequest(
                        "El jugador enviado no corresponde al participante."
                    );
                }


                // =================================================
                // TEMPORIZADORES
                // =================================================

                ActualizarTemporizadoresJugador(
                    jugador
                );


                // =================================================
                // JUGADOR BLOQUEADO
                // =================================================

                if (
                    !jugador.Vivo ||
                    jugador.Congelado ||
                    !jugador.PuedeMoverse
                )
                {
                    return Ok(
                        new MovimientoJuegoRespuestaDTO
                        {
                            MovimientoRealizado = false,

                            Mensaje =
                                "El jugador no puede moverse en este momento.",

                            Estado =
                                CrearRespuesta(
                                    estado
                                )
                        }
                    );
                }


                // =================================================
                // CONTROL DE VELOCIDAD SIN TASK.DELAY
                // =================================================

                /*
                 * Antes:
                 *
                 * Si Android enviaba movimiento cada 30 ms,
                 * el Back esperaba con Task.Delay y cada petición
                 * quedaba haciendo fila detrás del SemaphoreSlim.
                 *
                 * Ahora:
                 *
                 * Si llega antes del intervalo permitido,
                 * se descarta inmediatamente.
                 *
                 * NO se crea cola.
                 */


                int intervaloMinimoMs =
                    jugador.VelocidadExtraActiva
                        ? 95
                        : 135;


                DateTime ahoraUtc =
                    DateTime.UtcNow;


                if (
                    jugador.UltimoMovimientoUtc.HasValue
                )
                {
                    double transcurrido =
                        (
                            ahoraUtc -
                            jugador.UltimoMovimientoUtc.Value
                        )
                        .TotalMilliseconds;


                    if (
                        transcurrido <
                        intervaloMinimoMs
                    )
                    {
                        /*
                         * NO usamos:
                         *
                         * await Task.Delay(...)
                         *
                         * Simplemente devolvemos el estado actual.
                         */

                        return Ok(
                            new MovimientoJuegoRespuestaDTO
                            {
                                MovimientoRealizado = false,

                                Mensaje =
                                    "Movimiento recibido demasiado rápido.",

                                Estado =
                                    CrearRespuesta(
                                        estado
                                    )
                            }
                        );
                    }
                }


                // =================================================
                // DIRECCIÓN
                // =================================================

                string direccion =
                    NormalizarDireccion(
                        request.Direccion
                    );


                jugador.Direccion =
                    direccion;


                // =================================================
                // INTENTAR MOVIMIENTO
                // =================================================

                bool movimiento =
                    IntentarMoverJugador(
                        estado,
                        jugador,
                        direccion
                    );


                /*
                 * Registrar intento.
                 *
                 * También se registra contra una pared,
                 * evitando spam continuo.
                 */
                jugador.UltimoMovimientoUtc =
                    ahoraUtc;


                // =================================================
                // MOVIMIENTO REALIZADO
                // =================================================

                if (movimiento)
                {
                    ProcesarCelda(
                        estado,
                        jugador
                    );


                    ProcesarColisiones(
                        estado
                    );


                    ActualizarEstadoGeneral(
                        estado
                    );
                }



                // =================================================
                // BOTS
                // =================================================

                /*
                 * Podemos procesarlos aquí también.
                 *
                 * ProcesarBots posee su propio intervalo global,
                 * por lo que no se moverán más rápido porque
                 * lleguen muchas solicitudes.
                 */
                ProcesarBots(
                    estado
                );


                // =================================================
                // RESPUESTA
                // =================================================

                return Ok(
                    new MovimientoJuegoRespuestaDTO
                    {
                        MovimientoRealizado =
                            movimiento,

                        Mensaje =
                            movimiento
                                ? "Movimiento realizado."
                                : "No es posible avanzar en esa dirección.",

                        Estado =
                            CrearRespuesta(
                                estado
                            )
                    }
                );
            }
            finally
            {
                estado.BloqueoEstado.Release();
            }
        }


        // =========================================================
        // POST
        // api/Juego/{partidaId}/Finalizar
        // =========================================================

        /// <summary>
        /// Finaliza definitivamente una partida.
        ///
        /// Guarda:
        /// - Resultado.
        /// - Oro.
        /// - Estadísticas.
        /// - Ranking.
        /// </summary>
        [HttpPost("{partidaId:int}/Finalizar")]
        public async Task<ActionResult<FinalizarJuegoRespuestaDTO>>
            FinalizarPartida(
                int partidaId
            )
        {
            var estado =
                await ObtenerOCrearEstado(
                    partidaId
                );

            if (estado == null)
            {
                return NotFound(
                    "La partida no existe."
                );
            }


            await estado.BloqueoEstado.WaitAsync();

            try
            {
                ActualizarEstadoGeneral(
                    estado
                );


                if (!estado.PartidaFinalizada)
                {
                    DeterminarGanador(
                        estado,
                        "Partida finalizada."
                    );
                }


                /*
                 * ResultadoGuardado evita duplicar:
                 *
                 * - Oro.
                 * - Ranking.
                 * - Estadísticas.
                 * - ResultadoPartida.
                 */
                if (!estado.ResultadoGuardado)
                {
                    /*
                     * Lo marcamos ANTES del await.
                     *
                     * Como además estamos dentro del bloqueo,
                     * ningún otro cliente podrá entrar y guardar
                     * nuevamente el mismo resultado.
                     */
                    estado.ResultadoGuardado =
                        true;

                    try
                    {
                        await GuardarResultadoFinal(
                            estado
                        );
                    }
                    catch
                    {
                        /*
                         * Si SQL falla permitimos intentar
                         * nuevamente después.
                         */
                        estado.ResultadoGuardado =
                            false;

                        throw;
                    }
                }


                return Ok(
                    new FinalizarJuegoRespuestaDTO
                    {
                        Guardado = true,

                        Mensaje =
                            "Resultado guardado correctamente.",

                        Estado =
                            CrearRespuesta(
                                estado
                            )
                    }
                );
            }
            finally
            {
                estado.BloqueoEstado.Release();
            }
        }


        // =========================================================
        // OBTENER / CREAR ESTADO
        // =========================================================

        /// <summary>
        /// Obtiene el estado vivo de una partida.
        ///
        /// Si aún no existe:
        ///
        /// 1. Bloquea solamente la inicialización de esa partida.
        /// 2. Consulta SQL Server.
        /// 3. Carga sala, mapa y dificultad.
        /// 4. Carga participantes.
        /// 5. Carga skins equipadas.
        /// 6. Construye EstadoJuegoServidor.
        ///
        /// Esto evita que PC y Android creen dos estados diferentes
        /// cuando entran casi simultáneamente.
        /// </summary>
        private async Task<EstadoJuegoServidor?> ObtenerOCrearEstado(
            int partidaId
        )
        {
            // =====================================================
            // YA EXISTE
            // =====================================================

            if (
                PartidasActivas.TryGetValue(
                    partidaId,
                    out var existente
                )
            )
            {
                return existente;
            }


            // =====================================================
            // BLOQUEO DE INICIALIZACIÓN
            // =====================================================

            var bloqueoInicializacion =
                BloqueosInicializacion.GetOrAdd(
                    partidaId,
                    _ =>
                        new SemaphoreSlim(
                            1,
                            1
                        )
                );


            await bloqueoInicializacion.WaitAsync();

            try
            {
                /*
                 * Doble comprobación.
                 *
                 * Mientras esperábamos el bloqueo, otro cliente
                 * pudo haber terminado de crear la partida.
                 */
                if (
                    PartidasActivas.TryGetValue(
                        partidaId,
                        out existente
                    )
                )
                {
                    return existente;
                }


                // =================================================
                // SQL SERVER
                // =================================================

                var partida =
                    await _context.Partidas

                        .AsNoTracking()

                        .Include(
                            x =>
                                x.Sala
                        )

                        .Include(
                            x =>
                                x.Mapa
                        )

                        .Include(
                            x =>
                                x.Dificultad
                        )

                        .Include(
                            x =>
                                x.ParticipantesPartida
                        )
                            .ThenInclude(
                                x =>
                                    x.Usuario
                            )

                        .Include(
                            x =>
                                x.ParticipantesPartida
                        )
                            .ThenInclude(
                                x =>
                                    x.Rol
                            )

                        .FirstOrDefaultAsync(
                            x =>
                                x.PartidaId ==
                                partidaId
                        );


                if (partida == null)
                {
                    return null;
                }


                // =================================================
                // MAPA
                // =================================================

                int mapaId =
                    partida.MapaId > 0
                        ? partida.MapaId
                        : 1;


                var mapa =
                    ObtenerMapa(
                        mapaId
                    );


                // =================================================
                // DURACIÓN
                // =================================================

                int duracion =
                    ObtenerDuracionMapa(
                        mapaId
                    );


                // =================================================
                // FECHA DE INICIO
                // =================================================

                DateTime fechaInicio =
                    partida.FechaInicio
                    ?? DateTime.Now;


                // =================================================
                // ESTADO PRINCIPAL
                // =================================================

                var estado =
                    new EstadoJuegoServidor
                    {
                        PartidaId =
                            partida.PartidaId,

                        SalaId =
                            partida.SalaId,

                        MapaId =
                            mapaId,

                        DificultadId =
                            partida.DificultadId,

                        EstadoPartida =
                            partida.EstadoPartida,

                        FechaInicio =
                            fechaInicio,

                        DuracionSegundos =
                            duracion,

                        Mapa =
                            mapa,

                        UltimoMovimientoBots =
                            DateTime.UtcNow
                    };


                // =================================================
                // MONEDAS INICIALES
                // =================================================

                estado.MonedasIniciales =
                    ContarMonedas(
                        mapa
                    );


                // =================================================
                // SKINS DE USUARIOS HUMANOS
                // =================================================

                var usuariosHumanosIds =
                    partida.ParticipantesPartida

                        .Where(
                            x =>
                                !x.EsBot &&
                                x.UsuarioId.HasValue
                        )

                        .Select(
                            x =>
                                x.UsuarioId!.Value
                        )

                        .Distinct()

                        .ToList();


                var skinsEquipadas =
                    usuariosHumanosIds.Count == 0

                        ? new List<UsuarioSkin>()

                        : await _context.UsuarioSkins

                            .AsNoTracking()

                            .Include(
                                x =>
                                    x.Skin
                            )

                            .Where(
                                x =>
                                    usuariosHumanosIds.Contains(
                                        x.UsuarioId
                                    )
                                    &&
                                    x.Equipada
                                    &&
                                    x.Skin.Activa
                            )

                            .ToListAsync();


                // =================================================
                // CREAR JUGADORES
                // =================================================

                int indicePacMan =
                    0;

                int indiceVillano =
                    0;


                foreach (
                    var participante
                    in partida.ParticipantesPartida
                )
                {
                    string nombreRol =
                        participante.Rol?.NombreRol
                        ?? "Pac-Man";


                    string equipo =
                        ObtenerEquipo(
                            nombreRol
                        );


                    // =============================================
                    // SKIN PREDETERMINADA
                    // =============================================

                    string nombreSkin =
                        ObtenerNombreSkinPredeterminada(
                            nombreRol
                        );


                    string claseSkin =
                        ObtenerClaseSkinPredeterminada(
                            nombreRol
                        );


                    // =============================================
                    // SKIN COMPRADA Y EQUIPADA
                    // =============================================

                    if (
                        !participante.EsBot &&
                        participante.UsuarioId.HasValue
                    )
                    {
                        var usuarioSkin =
                            skinsEquipadas

                                .Where(
                                    x =>
                                        x.UsuarioId ==
                                        participante.UsuarioId.Value
                                )

                                /*
                                 * Si accidentalmente existen varias
                                 * equipadas para el mismo rol,
                                 * utilizamos la más recientemente
                                 * obtenida.
                                 */
                                .Where(
                                    x =>
                                        TipoSkinCoincideConRol(
                                            x.Skin.TipoPersonaje,
                                            nombreRol
                                        )
                                )

                                .OrderByDescending(
                                    x =>
                                        x.FechaObtencion
                                )

                                .FirstOrDefault();


                        if (
                            usuarioSkin?.Skin != null
                        )
                        {
                            nombreSkin =
                                usuarioSkin.Skin.NombreSkin;


                            claseSkin =
                                CrearClaseCssSkin(
                                    usuarioSkin.Skin.NombreSkin,
                                    usuarioSkin.Skin.TipoPersonaje
                                );
                        }
                    }


                    // =============================================
                    // POSICIÓN INICIAL
                    // =============================================

                    var posicion =
                        ObtenerPosicionInicial(
                            mapa,
                            equipo,
                            indicePacMan,
                            indiceVillano
                        );


                    if (
                        equipo ==
                        "PacMan"
                    )
                    {
                        indicePacMan++;
                    }
                    else
                    {
                        indiceVillano++;
                    }


                    // =============================================
                    // AGREGAR AL ESTADO
                    // =============================================

                    estado.Jugadores.Add(
                        new JugadorServidor
                        {
                            ParticipanteId =
                                participante.ParticipanteId,

                            UsuarioId =
                                participante.UsuarioId,

                            NombreUsuario =
                                participante.EsBot
                                    ? "BOT"
                                    : (
                                        participante.Usuario?.NombreUsuario
                                        ?? "Jugador"
                                    ),

                            RolId =
                                participante.RolId,

                            Rol =
                                nombreRol,

                            Equipo =
                                equipo,

                            NombreSkin =
                                nombreSkin,

                            ClaseSkin =
                                claseSkin,

                            EsBot =
                                participante.EsBot,

                            PosicionX =
                                posicion.X,

                            PosicionY =
                                posicion.Y,

                            PosicionInicialX =
                                posicion.X,

                            PosicionInicialY =
                                posicion.Y,

                            Puntos =
                                participante.PuntosPartida,

                            EstadoJugador =
                                participante.EstadoJugador,

                            Vidas =
                                3,

                            Vivo =
                                true,

                            PuedeMoverse =
                                true,

                            Direccion =
                                equipo == "PacMan"
                                    ? "Derecha"
                                    : "Izquierda",

                            UltimoMovimientoUtc =
                                null
                        }
                    );
                }


                if (
                    estado.Jugadores.Count == 0
                )
                {
                    return null;
                }


                // =================================================
                // PUBLICAR ESTADO
                // =================================================

                PartidasActivas[
                    partidaId
                ] =
                    estado;


                return estado;
            }
            finally
            {
                bloqueoInicializacion.Release();
            }
        }


        // =========================================================
        // MOVIMIENTO EN EL LABERINTO
        // =========================================================

        /// <summary>
        /// Intenta mover una entidad una celda.
        /// </summary>
        private static bool IntentarMoverJugador(
            EstadoJuegoServidor estado,
            JugadorServidor jugador,
            string direccion
        )
        {
            int nuevoX =
                jugador.PosicionX;

            int nuevoY =
                jugador.PosicionY;


            switch (direccion)
            {
                case "Arriba":

                    nuevoY--;

                    break;


                case "Abajo":

                    nuevoY++;

                    break;


                case "Izquierda":

                    nuevoX--;

                    break;


                case "Derecha":

                    nuevoX++;

                    break;
            }


            int alto =
                estado.Mapa.Count;


            if (
                jugador.PosicionY < 0 ||
                jugador.PosicionY >= alto
            )
            {
                return false;
            }


            /*
             * Usamos el ancho de la FILA ACTUAL.
             *
             * Esto es más seguro que asumir que todas las filas
             * poseen exactamente la misma longitud.
             */
            int ancho =
                estado.Mapa[
                    jugador.PosicionY
                ].Length;


            // =====================================================
            // TÚNEL HORIZONTAL
            // =====================================================

            if (nuevoX < 0)
            {
                nuevoX =
                    ancho - 1;
            }

            else if (
                nuevoX >= ancho
            )
            {
                nuevoX =
                    0;
            }


            // =====================================================
            // LÍMITE VERTICAL
            // =====================================================

            if (
                nuevoY < 0 ||
                nuevoY >= alto
            )
            {
                return false;
            }


            /*
             * La fila destino puede tener una longitud diferente.
             */
            int anchoDestino =
                estado.Mapa[
                    nuevoY
                ].Length;


            if (
                nuevoX < 0 ||
                nuevoX >= anchoDestino
            )
            {
                return false;
            }


            char celda =
                estado.Mapa[
                    nuevoY
                ][
                    nuevoX
                ];


            // # = pared
            if (
                celda == '#'
            )
            {
                return false;
            }


            jugador.PosicionX =
                nuevoX;

            jugador.PosicionY =
                nuevoY;


            return true;
        }


        // =========================================================
        // PROCESAR CELDA
        // =========================================================

        /// <summary>
        /// Procesa el contenido del laberinto:
        ///
        /// . = punto.
        /// o = Power Pellet.
        /// F = fruta Pac-Man.
        /// M = fruta villanos.
        /// </summary>
        private static void ProcesarCelda(
            EstadoJuegoServidor estado,
            JugadorServidor jugador
        )
        {
            if (
                jugador.PosicionY < 0 ||
                jugador.PosicionY >= estado.Mapa.Count
            )
            {
                return;
            }


            if (
                jugador.PosicionX < 0 ||
                jugador.PosicionX >=
                    estado.Mapa[
                        jugador.PosicionY
                    ].Length
            )
            {
                return;
            }


            string clave =
                ObtenerClaveCelda(
                    jugador.PosicionX,
                    jugador.PosicionY
                );


            /*
             * Como todos los accesos a CeldasConsumidas
             * ocurren bajo BloqueoEstado, el HashSet ya no
             * puede modificarse mientras otro request lo enumera.
             */
            if (
                estado.CeldasConsumidas.Contains(
                    clave
                )
            )
            {
                return;
            }


            char simbolo =
                estado.Mapa[
                    jugador.PosicionY
                ][
                    jugador.PosicionX
                ];


            string equipo =
                jugador.Equipo;


            // =====================================================
            // PUNTO NORMAL
            // =====================================================

            if (
                simbolo == '.' &&
                equipo == "PacMan"
            )
            {
                estado.CeldasConsumidas.Add(
                    clave
                );


                int puntos =
                    jugador.DoblePuntajeActivo
                        ? 20
                        : 10;


                jugador.Puntos +=
                    puntos;


                jugador.OroGanado +=
                    1;


                estado.PuntosPacMan +=
                    puntos;


                estado.OroPacMan +=
                    1;
            }


            // =====================================================
            // POWER PELLET
            // =====================================================

            else if (
                simbolo == 'o' &&
                equipo == "PacMan"
            )
            {
                estado.CeldasConsumidas.Add(
                    clave
                );


                jugador.Puntos +=
                    50;


                jugador.OroGanado +=
                    3;


                estado.PuntosPacMan +=
                    50;


                estado.OroPacMan +=
                    3;


                /*
                 * Pac-Man puede derrotar villanos
                 * durante 10 segundos.
                 */
                jugador.PowerHasta =
                    DateTime.UtcNow
                        .AddSeconds(
                            10
                        );
            }


            // =====================================================
            // FRUTA PAC-MAN
            // =====================================================

            else if (
                simbolo == 'F' &&
                equipo == "PacMan"
            )
            {
                estado.CeldasConsumidas.Add(
                    clave
                );


                jugador.FrutasConsumidas++;


                ActivarPoderPacMan(
                    jugador
                );
            }


            // =====================================================
            // FRUTA VILLANO
            // =====================================================

            else if (
                simbolo == 'M' &&
                equipo == "Villanos"
            )
            {
                estado.CeldasConsumidas.Add(
                    clave
                );


                jugador.FrutasConsumidas++;


                ActivarPoderVillano(
                    jugador
                );
            }
        }


        // =========================================================
        // PODERES PAC-MAN
        // =========================================================

        private static void ActivarPoderPacMan(
            JugadorServidor jugador
        )
        {
            int poder =
                Random.Shared.Next(
                    1,
                    4
                );


            switch (poder)
            {
                // ESCUDO
                case 1:

                    jugador.EscudoHasta =
                        DateTime.UtcNow
                            .AddSeconds(
                                8
                            );

                    break;


                // DOBLE PUNTAJE
                case 2:

                    jugador.DoblePuntajeHasta =
                        DateTime.UtcNow
                            .AddSeconds(
                                12
                            );

                    break;


                // VELOCIDAD
                default:

                    jugador.VelocidadHasta =
                        DateTime.UtcNow
                            .AddSeconds(
                                10
                            );

                    break;
            }
        }


        // =========================================================
        // PODERES VILLANOS
        // =========================================================

        private static void ActivarPoderVillano(
            JugadorServidor jugador
        )
        {
            int poder =
                Random.Shared.Next(
                    1,
                    4
                );


            switch (poder)
            {
                // FUERZA
                case 1:

                    jugador.FuerzaHasta =
                        DateTime.UtcNow
                            .AddSeconds(
                                10
                            );

                    break;


                // VELOCIDAD
                case 2:

                    jugador.VelocidadHasta =
                        DateTime.UtcNow
                            .AddSeconds(
                                10
                            );

                    break;


                // VISIÓN
                default:

                    jugador.VisionHasta =
                        DateTime.UtcNow
                            .AddSeconds(
                                12
                            );

                    break;
            }
        }


        // =========================================================
        // COLISIONES
        // =========================================================

        private static void ProcesarColisiones(
            EstadoJuegoServidor estado
        )
        {
            var pacmans =
                estado.Jugadores

                    .Where(
                        x =>
                            x.Equipo == "PacMan" &&
                            x.Vivo
                    )

                    .ToList();


            var villanos =
                estado.Jugadores

                    .Where(
                        x =>
                            x.Equipo == "Villanos" &&
                            x.Vivo
                    )

                    .ToList();


            foreach (
                var pacman
                in pacmans
            )
            {
                foreach (
                    var villano
                    in villanos
                )
                {
                    if (
                        pacman.PosicionX !=
                            villano.PosicionX ||
                        pacman.PosicionY !=
                            villano.PosicionY
                    )
                    {
                        continue;
                    }


                    // =============================================
                    // PAC-MAN CON POWER
                    // =============================================

                    if (
                        pacman.PowerActivo
                    )
                    {
                        pacman.Puntos +=
                            200;


                        pacman.OroGanado +=
                            5;


                        estado.PuntosPacMan +=
                            200;


                        estado.OroPacMan +=
                            5;


                        ReaparecerVillano(
                            villano
                        );


                        continue;
                    }


                    // =============================================
                    // ESCUDO
                    // =============================================

                    if (
                        pacman.EscudoActivo &&
                        !villano.FuerzaActiva
                    )
                    {
                        /*
                         * Consumir escudo.
                         */
                        pacman.EscudoHasta =
                            DateTime.UtcNow;


                        continue;
                    }


                    // =============================================
                    // VILLANO ATRAPA PAC-MAN
                    // =============================================

                    estado.PuntosVillanos +=
                        150;


                    estado.OroVillanos +=
                        4;


                    villano.Puntos +=
                        150;


                    villano.OroGanado +=
                        4;


                    QuitarVidaPacMan(
                        pacman
                    );


                    /*
                     * Una vez eliminado/afectado no continuamos
                     * aplicando varias colisiones en el mismo tick.
                     *
                     * Evita perder dos o tres vidas de golpe cuando
                     * varios enemigos coinciden en la misma celda.
                     */
                    break;
                }
            }
        }


        // =========================================================
        // QUITAR VIDA
        // =========================================================

        private static void QuitarVidaPacMan(
            JugadorServidor jugador
        )
        {
            /*
             * Protección adicional.
             *
             * Si ya está esperando reaparición no debe
             * perder otra vida.
             */
            if (
                !jugador.Vivo
            )
            {
                return;
            }


            jugador.Vidas--;


            if (
                jugador.Vidas <= 0
            )
            {
                jugador.Vidas =
                    0;


                jugador.Vivo =
                    false;


                jugador.PuedeMoverse =
                    false;


                jugador.ReaparicionHasta =
                    null;


                return;
            }


            jugador.Vivo =
                false;


            jugador.PuedeMoverse =
                false;


            jugador.ReaparicionHasta =
                DateTime.UtcNow
                    .AddSeconds(
                        2
                    );
        }


        // =========================================================
        // REAPARECER VILLANO
        // =========================================================

        private static void ReaparecerVillano(
            JugadorServidor jugador
        )
        {
            jugador.PosicionX =
                jugador.PosicionInicialX;


            jugador.PosicionY =
                jugador.PosicionInicialY;


            jugador.CongeladoHasta =
                DateTime.UtcNow
                    .AddSeconds(
                        2
                    );


            jugador.UltimoMovimientoUtc =
                null;
        }


        // =========================================================
        // TEMPORIZADORES DEL JUGADOR
        // =========================================================

        private static void ActualizarTemporizadoresJugador(
            JugadorServidor jugador
        )
        {
            DateTime ahora =
                DateTime.UtcNow;


            // =====================================================
            // REAPARICIÓN DE PAC-MAN
            // =====================================================

            if (
                !jugador.Vivo &&
                jugador.Vidas > 0 &&
                jugador.ReaparicionHasta.HasValue &&
                jugador.ReaparicionHasta.Value <= ahora
            )
            {
                jugador.Vivo =
                    true;


                jugador.PuedeMoverse =
                    true;


                jugador.PosicionX =
                    jugador.PosicionInicialX;


                jugador.PosicionY =
                    jugador.PosicionInicialY;


                jugador.ReaparicionHasta =
                    null;


                jugador.UltimoMovimientoUtc =
                    null;
            }


            // =====================================================
            // HABILITAR MOVIMIENTO
            // =====================================================

            if (
                jugador.Vivo &&
                !jugador.Congelado
            )
            {
                jugador.PuedeMoverse =
                    true;
            }


            if (
                jugador.Congelado
            )
            {
                jugador.PuedeMoverse =
                    false;
            }
        }


        // =========================================================
        // ESTADO GENERAL
        // =========================================================

        private static void ActualizarEstadoGeneral(
            EstadoJuegoServidor estado
        )
        {
            foreach (
                var jugador
                in estado.Jugadores
            )
            {
                ActualizarTemporizadoresJugador(
                    jugador
                );
            }


            if (
                estado.PartidaFinalizada
            )
            {
                return;
            }


            // =====================================================
            // TIEMPO TERMINADO
            // =====================================================

            if (
                ObtenerTiempoRestante(
                    estado
                ) <= 0
            )
            {
                DeterminarGanador(
                    estado,
                    "El tiempo de la partida terminó."
                );


                return;
            }


            // =====================================================
            // TODOS LOS PAC-MAN ELIMINADOS
            // =====================================================

            bool pacManVivo =
                estado.Jugadores
                    .Any(
                        x =>
                            x.Equipo == "PacMan" &&
                            x.Vidas > 0
                    );


            if (
                !pacManVivo
            )
            {
                estado.EquipoGanador =
                    "Villanos";


                estado.MensajeFinal =
                    "Los villanos eliminaron a todos los Pac-Man.";


                estado.PartidaFinalizada =
                    true;


                estado.EstadoPartida =
                    "Finalizada";


                return;
            }


            // =====================================================
            // PAC-MAN LIMPIÓ EL MAPA
            // =====================================================

            int restantes =
                ObtenerMonedasRestantes(
                    estado
                );


            if (
                restantes <= 0
            )
            {
                estado.EquipoGanador =
                    "PacMan";


                estado.MensajeFinal =
                    "Pac-Man limpió el laberinto.";


                estado.PartidaFinalizada =
                    true;


                estado.EstadoPartida =
                    "Finalizada";
            }
        }


        // =========================================================
        // DETERMINAR GANADOR
        // =========================================================

        private static void DeterminarGanador(
            EstadoJuegoServidor estado,
            string razon
        )
        {
            if (
                estado.PuntosPacMan >
                estado.PuntosVillanos
            )
            {
                estado.EquipoGanador =
                    "PacMan";
            }

            else if (
                estado.PuntosVillanos >
                estado.PuntosPacMan
            )
            {
                estado.EquipoGanador =
                    "Villanos";
            }

            else
            {
                bool pacmanVivo =
                    estado.Jugadores

                        .Any(
                            x =>
                                x.Equipo == "PacMan" &&
                                x.Vidas > 0
                        );


                estado.EquipoGanador =
                    pacmanVivo
                        ? "PacMan"
                        : "Villanos";
            }


            estado.MensajeFinal =
                razon;


            estado.PartidaFinalizada =
                true;


            estado.EstadoPartida =
                "Finalizada";
        }


        // =========================================================
        // BOTS
        // =========================================================

        /// <summary>
        /// Actualiza los bots.
        ///
        /// IMPORTANTE:
        ///
        /// Es síncrono.
        ///
        /// No genera Tasks ni delays.
        ///
        /// Solamente mueve bots si han pasado suficientes
        /// milisegundos desde el último tick.
        /// </summary>
        private static void ProcesarBots(
            EstadoJuegoServidor estado
        )
        {
            if (
                estado.PartidaFinalizada
            )
            {
                return;
            }


            DateTime ahora =
                DateTime.UtcNow;


            /*
             * 260 ms:
             *
             * Movimiento suficientemente fluido,
             * pero sin saturar Back ni Android.
             */
            const int intervaloBotsMs =
                260;


            if (
                (
                    ahora -
                    estado.UltimoMovimientoBots
                ).TotalMilliseconds <
                intervaloBotsMs
            )
            {
                return;
            }


            estado.UltimoMovimientoBots =
                ahora;


            var bots =
                estado.Jugadores

                    .Where(
                        x =>
                            x.EsBot &&
                            x.Vivo &&
                            !x.Congelado
                    )

                    .ToList();


            foreach (
                var bot
                in bots
            )
            {
                MoverBot(
                    estado,
                    bot
                );


                ProcesarCelda(
                    estado,
                    bot
                );
            }


            ProcesarColisiones(
                estado
            );


            ActualizarEstadoGeneral(
                estado
            );
        }


        // =========================================================
        // IA DE BOT
        // =========================================================

        private static void MoverBot(
            EstadoJuegoServidor estado,
            JugadorServidor bot
        )
        {
            string[] direcciones =
            {
                "Arriba",
                "Abajo",
                "Izquierda",
                "Derecha"
            };


            JugadorServidor? objetivo =
                null;


            // =====================================================
            // VILLANO BUSCA PAC-MAN
            // =====================================================

            if (
                bot.Equipo ==
                "Villanos"
            )
            {
                objetivo =
                    estado.Jugadores

                        .Where(
                            x =>
                                x.Equipo == "PacMan" &&
                                x.Vivo
                        )

                        .OrderBy(
                            x =>
                                Distancia(
                                    bot,
                                    x
                                )
                        )

                        .FirstOrDefault();
            }


            var candidatas =
                new List<string>(
                    4
                );


            // =====================================================
            // PRIORIZAR OBJETIVO
            // =====================================================

            if (
                objetivo != null
            )
            {
                /*
                 * Se alterna la prioridad horizontal/vertical
                 * para que los bots no parezcan tan rígidos.
                 */

                bool horizontalPrimero =
                    Random.Shared.Next(
                        0,
                        2
                    ) == 0;


                if (horizontalPrimero)
                {
                    AgregarDireccionHorizontal(
                        candidatas,
                        bot,
                        objetivo
                    );


                    AgregarDireccionVertical(
                        candidatas,
                        bot,
                        objetivo
                    );
                }
                else
                {
                    AgregarDireccionVertical(
                        candidatas,
                        bot,
                        objetivo
                    );


                    AgregarDireccionHorizontal(
                        candidatas,
                        bot,
                        objetivo
                    );
                }
            }


            // =====================================================
            // RESPALDO ALEATORIO
            // =====================================================

            /*
             * Evitamos OrderBy(Random), que genera más
             * asignaciones de memoria.
             *
             * Con cuatro direcciones no necesitamos LINQ
             * para mezclarlas.
             */
            int inicio =
                Random.Shared.Next(
                    0,
                    direcciones.Length
                );


            for (
                int i = 0;
                i < direcciones.Length;
                i++
            )
            {
                string direccion =
                    direcciones[
                        (
                            inicio + i
                        )
                        %
                        direcciones.Length
                    ];


                if (
                    !candidatas.Contains(
                        direccion
                    )
                )
                {
                    candidatas.Add(
                        direccion
                    );
                }
            }


            // =====================================================
            // INTENTAR
            // =====================================================

            foreach (
                var direccion
                in candidatas
            )
            {
                if (
                    IntentarMoverJugador(
                        estado,
                        bot,
                        direccion
                    )
                )
                {
                    bot.Direccion =
                        direccion;


                    break;
                }
            }
        }


        // =========================================================
        // IA - DIRECCIÓN HORIZONTAL
        // =========================================================

        private static void AgregarDireccionHorizontal(
            List<string> candidatas,
            JugadorServidor origen,
            JugadorServidor objetivo
        )
        {
            if (
                objetivo.PosicionX >
                origen.PosicionX
            )
            {
                candidatas.Add(
                    "Derecha"
                );
            }

            else if (
                objetivo.PosicionX <
                origen.PosicionX
            )
            {
                candidatas.Add(
                    "Izquierda"
                );
            }
        }


        // =========================================================
        // IA - DIRECCIÓN VERTICAL
        // =========================================================

        private static void AgregarDireccionVertical(
            List<string> candidatas,
            JugadorServidor origen,
            JugadorServidor objetivo
        )
        {
            if (
                objetivo.PosicionY >
                origen.PosicionY
            )
            {
                candidatas.Add(
                    "Abajo"
                );
            }

            else if (
                objetivo.PosicionY <
                origen.PosicionY
            )
            {
                candidatas.Add(
                    "Arriba"
                );
            }
        }


        // =========================================================
        // DISTANCIA MANHATTAN
        // =========================================================

        private static int Distancia(
            JugadorServidor a,
            JugadorServidor b
        )
        {
            return
                Math.Abs(
                    a.PosicionX -
                    b.PosicionX
                )
                +
                Math.Abs(
                    a.PosicionY -
                    b.PosicionY
                );
        }


        // =========================================================
        // GUARDAR RESULTADO FINAL
        // =========================================================

        /// <summary>
        /// Guarda:
        ///
        /// - ResultadoPartida.
        /// - Oro del usuario.
        /// - Transacción de oro.
        /// - Estadísticas.
        /// - Ranking.
        /// </summary>
        private async Task GuardarResultadoFinal(
            EstadoJuegoServidor estado
        )
        {
            var partida =
                await _context.Partidas

                    .FirstOrDefaultAsync(
                        x =>
                            x.PartidaId ==
                            estado.PartidaId
                    );


            if (
                partida == null
            )
            {
                return;
            }


            partida.EstadoPartida =
                "Finalizada";


            partida.FechaFin =
                DateTime.Now;


            // =====================================================
            // HUMANOS
            // =====================================================

            var humanos =
                estado.Jugadores

                    .Where(
                        x =>
                            !x.EsBot &&
                            x.UsuarioId.HasValue
                    )

                    .OrderByDescending(
                        x =>
                            x.Puntos
                    )

                    .ToList();


            /*
             * Para reducir viajes a SQL Server cargamos primero
             * los IDs necesarios.
             */
            var usuariosIds =
                humanos

                    .Select(
                        x =>
                            x.UsuarioId!.Value
                    )

                    .Distinct()

                    .ToList();


            var usuarios =
                await _context.Usuarios

                    .Where(
                        x =>
                            usuariosIds.Contains(
                                x.UsuarioId
                            )
                    )

                    .ToDictionaryAsync(
                        x =>
                            x.UsuarioId
                    );


            var estadisticas =
                await _context.EstadisticasJugadors

                    .Where(
                        x =>
                            usuariosIds.Contains(
                                x.UsuarioId
                            )
                    )

                    .ToDictionaryAsync(
                        x =>
                            x.UsuarioId
                    );


            var rankingsExistentes =
                await _context.RankingGlobals

                    .Where(
                        x =>
                            usuariosIds.Contains(
                                x.UsuarioId
                            )
                    )

                    .ToDictionaryAsync(
                        x =>
                            x.UsuarioId
                    );


            var resultadosExistentes =
                await _context.ResultadoPartida

                    .Where(
                        x =>
                            x.PartidaId ==
                                estado.PartidaId
                            &&
                            usuariosIds.Contains(
                                x.UsuarioId
                            )
                    )

                    .Select(
                        x =>
                            x.UsuarioId
                    )

                    .ToHashSetAsync();


            int posicion =
                1;


            foreach (
                var jugador
                in humanos
            )
            {
                int usuarioId =
                    jugador.UsuarioId!.Value;


                // =================================================
                // RESULTADO
                // =================================================

                if (
                    !resultadosExistentes.Contains(
                        usuarioId
                    )
                )
                {
                    _context.ResultadoPartida.Add(
                        new ResultadoPartidum
                        {
                            PartidaId =
                                estado.PartidaId,

                            UsuarioId =
                                usuarioId,

                            RolId =
                                jugador.RolId,

                            PosicionFinal =
                                posicion,

                            PuntosObtenidos =
                                jugador.Puntos,

                            OroGanado =
                                jugador.OroGanado,

                            FechaRegistro =
                                DateTime.Now
                        }
                    );
                }


                // =================================================
                // ORO
                // =================================================

                if (
                    usuarios.TryGetValue(
                        usuarioId,
                        out var usuario
                    )
                )
                {
                    usuario.OroActual +=
                        jugador.OroGanado;
                }


                // =================================================
                // TRANSACCIÓN
                // =================================================

                if (
                    jugador.OroGanado > 0
                )
                {
                    _context.TransaccionesOros.Add(
                        new TransaccionesOro
                        {
                            UsuarioId =
                                usuarioId,

                            Cantidad =
                                jugador.OroGanado,

                            TipoMovimiento =
                                "Partida",

                            Descripcion =
                                $"Recompensa partida #{estado.PartidaId}",

                            FechaMovimiento =
                                DateTime.Now
                        }
                    );
                }


                // =================================================
                // ESTADÍSTICAS
                // =================================================

                bool gano =
                    jugador.Equipo ==
                    estado.EquipoGanador;


                if (
                    !estadisticas.TryGetValue(
                        usuarioId,
                        out var estadistica
                    )
                )
                {
                    estadistica =
                        new EstadisticasJugador
                        {
                            UsuarioId =
                                usuarioId,

                            PartidasJugadas =
                                1,

                            PartidasGanadas =
                                gano
                                    ? 1
                                    : 0,

                            PartidasPerdidas =
                                gano
                                    ? 0
                                    : 1,

                            FrutasConsumidas =
                                jugador.FrutasConsumidas,

                            OroGanado =
                                jugador.OroGanado
                        };


                    _context.EstadisticasJugadors.Add(
                        estadistica
                    );
                }

                else
                {
                    estadistica.PartidasJugadas++;


                    if (gano)
                    {
                        estadistica.PartidasGanadas++;
                    }
                    else
                    {
                        estadistica.PartidasPerdidas++;
                    }


                    estadistica.FrutasConsumidas +=
                        jugador.FrutasConsumidas;


                    estadistica.OroGanado +=
                        jugador.OroGanado;
                }


                // =================================================
                // RANKING
                // =================================================

                if (
                    !rankingsExistentes.TryGetValue(
                        usuarioId,
                        out var ranking
                    )
                )
                {
                    ranking =
                        new RankingGlobal
                        {
                            UsuarioId =
                                usuarioId,

                            Puntos =
                                jugador.Puntos,

                            PosicionActual =
                                null,

                            FechaActualizacion =
                                DateTime.Now
                        };


                    _context.RankingGlobals.Add(
                        ranking
                    );
                }

                else
                {
                    ranking.Puntos +=
                        jugador.Puntos;


                    ranking.FechaActualizacion =
                        DateTime.Now;
                }


                posicion++;
            }


            // =====================================================
            // GUARDAR PARTIDA + ORO + RESULTADOS
            // =====================================================

            await _context.SaveChangesAsync();


            // =====================================================
            // RECALCULAR RANKING
            // =====================================================

            var rankings =
                await _context.RankingGlobals

                    .OrderByDescending(
                        x =>
                            x.Puntos
                    )

                    .ToListAsync();


            int numero =
                1;


            foreach (
                var item
                in rankings
            )
            {
                item.PosicionActual =
                    numero++;
            }


            await _context.SaveChangesAsync();
        }


        // =========================================================
        // CREAR RESPUESTA
        // =========================================================

        private static JuegoRespuestaDTO CrearRespuesta(
            EstadoJuegoServidor estado
        )
        {
            foreach (
                var jugador
                in estado.Jugadores
            )
            {
                ActualizarTemporizadoresJugador(
                    jugador
                );
            }


            int restantes =
                ObtenerMonedasRestantes(
                    estado
                );


            return new JuegoRespuestaDTO
            {
                PartidaId =
                    estado.PartidaId,

                SalaId =
                    estado.SalaId,

                MapaId =
                    estado.MapaId,

                DificultadId =
                    estado.DificultadId,

                EstadoPartida =
                    estado.EstadoPartida,

                DuracionSegundos =
                    estado.DuracionSegundos,

                TiempoRestante =
                    ObtenerTiempoRestante(
                        estado
                    ),

                PartidaFinalizada =
                    estado.PartidaFinalizada,

                EquipoGanador =
                    estado.EquipoGanador,

                MensajeFinal =
                    estado.MensajeFinal,

                PuntosPacMan =
                    estado.PuntosPacMan,

                PuntosVillanos =
                    estado.PuntosVillanos,

                OroPacMan =
                    estado.OroPacMan,

                OroVillanos =
                    estado.OroVillanos,

                MonedasIniciales =
                    estado.MonedasIniciales,

                MonedasRestantes =
                    restantes,

                /*
                 * El mapa no se modifica durante una partida,
                 * pero conservamos exactamente el DTO actual
                 * para no romper tu Front.
                 */
                Mapa =
                    estado.Mapa,

                /*
                 * Creamos snapshot mientras poseemos BloqueoEstado.
                 */
                CeldasConsumidas =
                    estado.CeldasConsumidas
                        .ToList(),

                Jugadores =
                    estado.Jugadores

                        .Select(
                            CrearJugadorRespuesta
                        )

                        .ToList()
            };
        }


        // =========================================================
        // CREAR RESPUESTA DEL JUGADOR
        // =========================================================

        private static JugadorJuegoRespuestaDTO CrearJugadorRespuesta(
            JugadorServidor jugador
        )
        {
            return new JugadorJuegoRespuestaDTO
            {
                ParticipanteId =
                    jugador.ParticipanteId,

                UsuarioId =
                    jugador.UsuarioId,

                NombreUsuario =
                    jugador.NombreUsuario,

                RolId =
                    jugador.RolId,

                Rol =
                    jugador.Rol,

                Equipo =
                    jugador.Equipo,

                NombreSkin =
                    jugador.NombreSkin,

                ClaseSkin =
                    jugador.ClaseSkin,

                EsBot =
                    jugador.EsBot,

                PosicionX =
                    jugador.PosicionX,

                PosicionY =
                    jugador.PosicionY,

                Direccion =
                    jugador.Direccion,

                Puntos =
                    jugador.Puntos,

                OroGanado =
                    jugador.OroGanado,

                FrutasConsumidas =
                    jugador.FrutasConsumidas,

                Vidas =
                    jugador.Vidas,

                Vivo =
                    jugador.Vivo,

                PuedeMoverse =
                    jugador.PuedeMoverse,

                EstadoJugador =
                    jugador.EstadoJugador,

                PowerActivo =
                    jugador.PowerActivo,

                SegundosPower =
                    SegundosRestantes(
                        jugador.PowerHasta
                    ),

                EscudoActivo =
                    jugador.EscudoActivo,

                SegundosEscudo =
                    SegundosRestantes(
                        jugador.EscudoHasta
                    ),

                DoblePuntajeActivo =
                    jugador.DoblePuntajeActivo,

                SegundosDoblePuntaje =
                    SegundosRestantes(
                        jugador.DoblePuntajeHasta
                    ),

                VelocidadExtraActiva =
                    jugador.VelocidadExtraActiva,

                SegundosVelocidad =
                    SegundosRestantes(
                        jugador.VelocidadHasta
                    ),

                FuerzaActiva =
                    jugador.FuerzaActiva,

                SegundosFuerza =
                    SegundosRestantes(
                        jugador.FuerzaHasta
                    ),

                Congelado =
                    jugador.Congelado,

                SegundosCongelado =
                    SegundosRestantes(
                        jugador.CongeladoHasta
                    ),

                VisionActiva =
                    jugador.VisionActiva,

                SegundosVision =
                    SegundosRestantes(
                        jugador.VisionHasta
                    ),

                SegundosReaparicion =
                    SegundosRestantes(
                        jugador.ReaparicionHasta
                    )
            };
        }


        // =========================================================
        // TIEMPO RESTANTE
        // =========================================================

        /// <summary>
        /// El servidor controla el reloj.
        ///
        /// Todos los clientes reciben exactamente el mismo
        /// tiempo derivado de FechaInicio.
        /// </summary>
        private static int ObtenerTiempoRestante(
            EstadoJuegoServidor estado
        )
        {
            DateTime fin =
                estado.FechaInicio
                    .AddSeconds(
                        estado.DuracionSegundos
                    );


            return Math.Max(
                0,

                (int)Math.Ceiling(
                    (
                        fin -
                        DateTime.Now
                    )
                    .TotalSeconds
                )
            );
        }


        // =========================================================
        // SEGUNDOS RESTANTES
        // =========================================================

        private static int SegundosRestantes(
            DateTime? hasta
        )
        {
            if (
                !hasta.HasValue
            )
            {
                return 0;
            }


            return Math.Max(
                0,

                (int)Math.Ceiling(
                    (
                        hasta.Value -
                        DateTime.UtcNow
                    )
                    .TotalSeconds
                )
            );
        }


        // =========================================================
        // MONEDAS RESTANTES
        // =========================================================

        private static int ObtenerMonedasRestantes(
            EstadoJuegoServidor estado
        )
        {
            /*
             * ESTA ERA UNA ZONA IMPORTANTE DEL PROBLEMA.
             *
             * Antes un request podía enumerar CeldasConsumidas
             * mientras otro request agregaba una celda.
             *
             * HashSet no soporta esa modificación concurrente.
             *
             * Ahora este método siempre se ejecuta mientras
             * BloqueoEstado está tomado.
             */

            int consumidas =
                0;


            foreach (
                string clave
                in estado.CeldasConsumidas
            )
            {
                var partes =
                    clave.Split(
                        ':'
                    );


                if (
                    partes.Length != 2
                )
                {
                    continue;
                }


                if (
                    !int.TryParse(
                        partes[0],
                        out int x
                    )
                )
                {
                    continue;
                }


                if (
                    !int.TryParse(
                        partes[1],
                        out int y
                    )
                )
                {
                    continue;
                }


                if (
                    y < 0 ||
                    y >= estado.Mapa.Count
                )
                {
                    continue;
                }


                if (
                    x < 0 ||
                    x >=
                        estado.Mapa[y].Length
                )
                {
                    continue;
                }


                char simbolo =
                    estado.Mapa[
                        y
                    ][
                        x
                    ];


                /*
                 * Solo puntos y Power Pellets cuentan
                 * para terminar el laberinto.
                 */
                if (
                    simbolo == '.' ||
                    simbolo == 'o'
                )
                {
                    consumidas++;
                }
            }


            return Math.Max(
                0,

                estado.MonedasIniciales -
                consumidas
            );
        }


        // =========================================================
        // CONTAR MONEDAS
        // =========================================================

        private static int ContarMonedas(
            List<string> mapa
        )
        {
            int total =
                0;


            foreach (
                string fila
                in mapa
            )
            {
                foreach (
                    char celda
                    in fila
                )
                {
                    if (
                        celda == '.' ||
                        celda == 'o'
                    )
                    {
                        total++;
                    }
                }
            }


            return total;
        }


        // =========================================================
        // CLAVE DE CELDA
        // =========================================================

        private static string ObtenerClaveCelda(
            int x,
            int y
        )
        {
            return $"{x}:{y}";
        }


        // =========================================================
        // NORMALIZAR DIRECCIÓN
        // =========================================================

        private static string NormalizarDireccion(
            string direccion
        )
        {
            string valor =
                (
                    direccion ??
                    string.Empty
                )

                .Trim()

                .ToLowerInvariant();


            return valor switch
            {
                "arriba" =>
                    "Arriba",

                "abajo" =>
                    "Abajo",

                "izquierda" =>
                    "Izquierda",

                "derecha" =>
                    "Derecha",

                _ =>
                    "Derecha"
            };
        }


        // =========================================================
        // AQUÍ CONTINÚA LA PARTE 2
        //
        // - SKINS
        // - EQUIPOS
        // - POSICIONES INICIALES
        // - DURACIÓN
        // - LOS 5 LABERINTOS
        // - EstadoJuegoServidor
        // - JugadorServidor
        // - DTOs
        // =========================================================


        // =====================================================
        // VALIDAR TIPO DE SKIN SEGÚN ROL
        // =====================================================

        private static bool TipoSkinCoincideConRol(
            string? tipoPersonaje,
            string? rol
        )
        {
            string tipo =
                NormalizarTextoSkin(
                    tipoPersonaje
                );

            string nombreRol =
                NormalizarTextoSkin(
                    rol
                );

            if (
                nombreRol.Contains(
                    "pacman"
                )
            )
            {
                return tipo.Contains(
                    "pacman"
                );
            }

            if (
                nombreRol.Contains(
                    "fantasma"
                )
            )
            {
                return tipo.Contains(
                    "fantasma"
                );
            }

            if (
                nombreRol.Contains(
                    "monstruo"
                )
            )
            {
                return tipo.Contains(
                    "monstruo"
                );
            }

            return false;
        }

        private static string ObtenerNombreSkinPredeterminada(
            string? rol
        )
        {
            string normal =
                NormalizarTextoSkin(
                    rol
                );

            if (
                normal.Contains(
                    "fantasma"
                )
            )
            {
                return "Rojo";
            }

            if (
                normal.Contains(
                    "monstruo"
                )
            )
            {
                return "Demonio";
            }

            return "Clásico";
        }


        // =========================================================
        // CLASE CSS GRATUITA
        // =========================================================

        private static string ObtenerClaseSkinPredeterminada(
            string? rol
        )
        {
            string normal =
                NormalizarTextoSkin(
                    rol
                );

            if (
                normal.Contains(
                    "fantasma"
                )
            )
            {
                return "ghost-rojo";
            }

            if (
                normal.Contains(
                    "monstruo"
                )
            )
            {
                return "monster-demonio";
            }

            return "pacman-clasico";
        }


        // =========================================================
        // CONVERTIR SKIN DE BD A CLASE CSS
        // =========================================================

        private static string CrearClaseCssSkin(
            string? nombreSkin,
            string? tipoPersonaje
        )
        {
            string nombre =
                NormalizarTextoSkin(
                    nombreSkin
                );

            string tipo =
                NormalizarTextoSkin(
                    tipoPersonaje
                );


            // =====================================================
            // PAC-MAN
            // =====================================================

            if (
                tipo.Contains(
                    "pacman"
                )
            )
            {
                return nombre switch
                {
                    "clasico" =>
                        "pacman-clasico",

                    "classic" =>
                        "pacman-clasico",

                    "hielo" =>
                        "pacman-hielo",

                    "ice" =>
                        "pacman-hielo",

                    "lava" =>
                        "pacman-lava",

                    "neon" =>
                        "pacman-neon",

                    "rey" =>
                        "pacman-rey",

                    "king" =>
                        "pacman-rey",

                    "galaxia" =>
                        "pacman-galaxia",

                    "galaxy" =>
                        "pacman-galaxia",

                    _ =>
                        "pacman-clasico"
                };
            }


            // =====================================================
            // FANTASMA
            // =====================================================

            if (
                tipo.Contains(
                    "fantasma"
                )
            )
            {
                return nombre switch
                {
                    "rojo" =>
                        "ghost-rojo",

                    "clasico" =>
                        "ghost-rojo",

                    "classic" =>
                        "ghost-rojo",

                    "hielo" =>
                        "ghost-hielo",

                    "ice" =>
                        "ghost-hielo",

                    "sombra" =>
                        "ghost-sombra",

                    "shadow" =>
                        "ghost-sombra",

                    "infernal" =>
                        "ghost-plasma",

                    "plasma" =>
                        "ghost-plasma",

                    "robot" =>
                        "ghost-cosmico",

                    "cosmico" =>
                        "ghost-cosmico",

                    "cosmica" =>
                        "ghost-cosmico",

                    _ =>
                        "ghost-rojo"
                };
            }


            // =====================================================
            // MONSTRUO
            // =====================================================

            if (
                tipo.Contains(
                    "monstruo"
                )
            )
            {
                return nombre switch
                {
                    "demonio" =>
                        "monster-demonio",

                    "oni" =>
                        "monster-oni",

                    "cyborg" =>
                        "monster-cyborg",

                    "robot" =>
                        "monster-cyborg",

                    "dragon" =>
                        "monster-dragon",

                    "hydra" =>
                        "monster-hydra",

                    "hidra" =>
                        "monster-hydra",

                    _ =>
                        "monster-demonio"
                };
            }


            return "pacman-clasico";
        }


        // =========================================================
        // NORMALIZAR NOMBRE DE SKIN
        // =========================================================

        private static string NormalizarTextoSkin(
            string? texto
        )
        {
            return (
                texto ??
                string.Empty
            )
                .Trim()
                .ToLowerInvariant()

                .Replace(
                    "á",
                    "a"
                )

                .Replace(
                    "é",
                    "e"
                )

                .Replace(
                    "í",
                    "i"
                )

                .Replace(
                    "ó",
                    "o"
                )

                .Replace(
                    "ú",
                    "u"
                )

                .Replace(
                    "ü",
                    "u"
                )

                .Replace(
                    "-",
                    ""
                )

                .Replace(
                    "_",
                    ""
                )

                .Replace(
                    " ",
                    ""
                );
        }


        // =========================================================
        // EQUIPO SEGÚN ROL
        // =========================================================

        private static string ObtenerEquipo(
            string rol
        )
        {
            string normal =
                (
                    rol ??
                    string.Empty
                )
                .ToLowerInvariant()
                .Replace("-", "")
                .Replace("_", "")
                .Replace(" ", "");


            if (
                normal.Contains(
                    "pacman"
                )
            )
            {
                return "PacMan";
            }


            /*
             * Fantasma y Monstruo
             * pertenecen al equipo Villanos.
             */
            return "Villanos";
        }


        // =========================================================
        // POSICIONES INICIALES
        // =========================================================

        private static Posicion ObtenerPosicionInicial(
            List<string> mapa,
            string equipo,
            int indicePacMan,
            int indiceVillano
        )
        {
            var libres =
                new List<Posicion>();


            /*
             * Buscar todas las celdas transitables.
             */
            for (
                int y = 1;
                y < mapa.Count - 1;
                y++
            )
            {
                for (
                    int x = 1;
                    x < mapa[y].Length - 1;
                    x++
                )
                {
                    if (
                        mapa[y][x] != '#'
                    )
                    {
                        libres.Add(
                            new Posicion(
                                x,
                                y
                            )
                        );
                    }
                }
            }


            if (
                libres.Count == 0
            )
            {
                return new Posicion(
                    1,
                    1
                );
            }


            // =====================================================
            // PAC-MAN
            // =====================================================

            if (
                equipo ==
                "PacMan"
            )
            {
                int indice =
                    Math.Min(
                        indicePacMan * 2,
                        libres.Count - 1
                    );


                return libres[
                    indice
                ];
            }


            // =====================================================
            // VILLANOS
            // =====================================================

            int indiceDesdeFinal =
                Math.Max(
                    0,

                    libres.Count -
                    1 -
                    indiceVillano * 2
                );


            return libres[
                indiceDesdeFinal
            ];
        }


        // =========================================================
        // DURACIÓN DE LOS CINCO MAPAS
        // =========================================================

        /*
         * Mapa 1 = 5:00
         * Mapa 2 = 4:30
         * Mapa 3 = 4:00
         * Mapa 4 = 3:30
         * Mapa 5 = 3:00
         */

        private static int ObtenerDuracionMapa(
            int mapaId
        )
        {
            return mapaId switch
            {
                1 => 300,

                2 => 270,

                3 => 240,

                4 => 210,

                5 => 180,

                _ => 300
            };
        }


        // =========================================================
        // OBTENER MAPA
        // =========================================================

        /*
         * Todos conservan:
         *
         * 29 columnas
         * 21 filas
         *
         * Pero cada estructura es distinta.
         *
         * Símbolos:
         *
         * # = pared
         * . = punto
         * o = Power Pellet
         * F = fruta Pac-Man
         * M = fruta villanos
         * T = túnel
         */

        private static List<string> ObtenerMapa(
            int mapaId
        )
        {
            return mapaId switch
            {
                2 =>
                    Mapa2(),

                3 =>
                    Mapa3(),

                4 =>
                    Mapa4(),

                5 =>
                    Mapa5(),

                _ =>
                    Mapa1()
            };
        }


        // =========================================================
        // MAPA 1
        // LABERINTO CLÁSICO
        // =========================================================

        private static List<string> Mapa1()
        {
            return new List<string>
            {
                "#############################",
                "#o.........................o#",
                "#...........................#",
                "#..F.###.#####.#####.###.F..#",
                "#...........................#",
                "#.....#...............#.....#",
                "#.....#...............#.....#",
                "#....###.#####.#####.###....#",
                "#...........................#",
                "#.....#...###...###...#.....#",
                "T.........#...M...#.........T",
                "#.....#...###...###...#.....#",
                "#...........................#",
                "#....###.#####.#####.###....#",
                "#.....#...............#.....#",
                "#.....#...............#.....#",
                "#...........................#",
                "#..F.###.#####.#####.###.F..#",
                "#...........................#",
                "#o.........................o#",
                "#############################"
            };
        }


        // =========================================================
        // MAPA 2
        // TORRES VERTICALES
        // =========================================================

        private static List<string> Mapa2()
        {
            return new List<string>
            {
                "#############################",
                "#o.........................o#",
                "#...#...#...#...#...#...#...#",
                "#..F#.......#.......#....F..#",
                "#.......#.......#.......#...#",
                "#.#########.#...#...#...#...#",
                "#...#...#...#...#...#...#...#",
                "#...#.......#.......#.......#",
                "#.......#.......#.......#...#",
                "#...#...#...#...#...#...#...#",
                "T...#...#.#########.#...#...T",
                "#...#.......#.M.....#.......#",
                "#.......#.......#.......#...#",
                "#...#...#...#...#...#...#...#",
                "#...#...#...#...#...#...#...#",
                "#...#.......#.....#########.#",
                "#.......#.......#.......#...#",
                "#..F#...#...#...#...#...#F..#",
                "#...#.......#.......#.......#",
                "#o.........................o#",
                "#############################"
            };
        }


        // =========================================================
        // MAPA 3
        // ANILLOS NEÓN
        // =========================================================

        private static List<string> Mapa3()
        {
            return new List<string>
            {
                "#############################",
                "#o.........................o#",
                "#..F.....................F..#",
                "#..####.######.######.####..#",
                "#..#.....................#..#",
                "#..#.....................#..#",
                "#.....####.#######.####.....#",
                "#..#..#...............#..#..#",
                "#..#..#..####...####..#..#..#",
                "#..#.....................#..#",
                "T.....#.......M.......#.....T",
                "#..#.....................#..#",
                "#..#..#..####...####..#..#..#",
                "#..#..#...............#..#..#",
                "#.....####.#######.####.....#",
                "#..#.....................#..#",
                "#..#.....................#..#",
                "#..####.######.######.####..#",
                "#....F.................F....#",
                "#o.........................o#",
                "#############################"
            };
        }


        // =========================================================
        // MAPA 4
        // CUATRO ARENAS
        // =========================================================

        private static List<string> Mapa4()
        {
            return new List<string>
            {
                "#############################",
                "#o.........................o#",
                "#...F...................F...#",
                "#..###..###.......###..###..#",
                "#..#......#.......#......#..#",
                "#..#......#...#...#......#..#",
                "#..#..........#...#.........#",
                "#..#......#...#...#......#..#",
                "#.............#.............#",
                "#...........................#",
                "T......#####..M..#####......T",
                "#...........................#",
                "#.............#.............#",
                "#..###..###...#...###..###..#",
                "#..#......#...#...#......#..#",
                "#..#......#...#...#......#..#",
                "#..#..............#.........#",
                "#..#......#.......#......#..#",
                "#.....F...............F.....#",
                "#o.........................o#",
                "#############################"
            };
        }


        // =========================================================
        // MAPA 5
        // ZIGZAG FINAL
        // =========================================================

        private static List<string> Mapa5()
        {
            return new List<string>
            {
                "#############################",
                "#o.........................o#",
                "#.###.#####.#####.######....#",
                "#..F..............#......F..#",
                "#....####.#####.#####.#####.#",
                "#.........#.................#",
                "#.###.#####.#####.######....#",
                "#.................#.........#",
                "#....####.##.....####.#####.#",
                "#.........#.................#",
                "T.............M.............T",
                "#.................#.........#",
                "#.###.#####.......######....#",
                "#.........#.................#",
                "#....####.#####.#####.#####.#",
                "#.................#.........#",
                "#.###.#####.#####.######....#",
                "#..F......#..............F..#",
                "#....####.#####.#####.#####.#",
                "#o.........................o#",
                "#############################"
            };
        }


        // =========================================================
        // ESTADO COMPLETO DE LA PARTIDA
        // =========================================================

        private sealed class EstadoJuegoServidor
        {
            public int PartidaId { get; set; }

            public int SalaId { get; set; }

            public int MapaId { get; set; }

            public int DificultadId { get; set; }

            public string EstadoPartida { get; set; } =
                "EnCurso";


            public DateTime FechaInicio { get; set; }


            public int DuracionSegundos { get; set; }


            public List<string> Mapa { get; set; } =
                new();


            public HashSet<string> CeldasConsumidas { get; set; } =
                new();


            public List<JugadorServidor> Jugadores { get; set; } =
                new();


            public int MonedasIniciales { get; set; }


            public int PuntosPacMan { get; set; }


            public int PuntosVillanos { get; set; }


            public int OroPacMan { get; set; }


            public int OroVillanos { get; set; }


            public bool PartidaFinalizada { get; set; }


            public string EquipoGanador { get; set; } =
                string.Empty;


            public string MensajeFinal { get; set; } =
                string.Empty;


            public bool ResultadoGuardado { get; set; }


            public DateTime UltimoMovimientoBots { get; set; }


            // =====================================================
            // BLOQUEO ÚNICO DEL ESTADO
            // =====================================================

            /*
             * CAMBIO IMPORTANTE.
             *
             * Antes existía:
             *
             * BloqueoMovimiento
             *
             * pero únicamente protegía POST /Mover.
             *
             * Eso permitía que mientras Android movía:
             *
             * - PC hiciera GET Estado.
             * - Otro GET procesara bots.
             * - Se enumeraran jugadores.
             * - Se enumeraran celdas consumidas.
             *
             * Ahora todo el estado compartido utiliza
             * el mismo SemaphoreSlim.
             */

            public SemaphoreSlim BloqueoEstado { get; } =
                new SemaphoreSlim(
                    1,
                    1
                );
        }


        // =========================================================
        // JUGADOR DEL SERVIDOR
        // =========================================================

        private sealed class JugadorServidor
        {
            public int ParticipanteId { get; set; }


            public int? UsuarioId { get; set; }


            public string NombreUsuario { get; set; } =
                string.Empty;


            public int RolId { get; set; }


            public string Rol { get; set; } =
                string.Empty;


            public string Equipo { get; set; } =
                string.Empty;


            // =====================================================
            // SKIN
            // =====================================================

            public string NombreSkin { get; set; } =
                string.Empty;


            public string ClaseSkin { get; set; } =
                string.Empty;


            public bool EsBot { get; set; }


            public int PosicionX { get; set; }


            public int PosicionY { get; set; }


            public int PosicionInicialX { get; set; }


            public int PosicionInicialY { get; set; }


            public string Direccion { get; set; } =
                "Derecha";


            // =====================================================
            // CONTROL DE VELOCIDAD
            // =====================================================

            public DateTime? UltimoMovimientoUtc { get; set; }


            public int Puntos { get; set; }


            public int OroGanado { get; set; }


            public int FrutasConsumidas { get; set; }


            public int Vidas { get; set; } =
                3;


            public bool Vivo { get; set; } =
                true;


            public bool PuedeMoverse { get; set; } =
                true;


            public string EstadoJugador { get; set; } =
                string.Empty;


            // =====================================================
            // PODERES
            // =====================================================

            public DateTime? PowerHasta { get; set; }


            public DateTime? EscudoHasta { get; set; }


            public DateTime? DoblePuntajeHasta { get; set; }


            public DateTime? VelocidadHasta { get; set; }


            public DateTime? FuerzaHasta { get; set; }


            public DateTime? CongeladoHasta { get; set; }


            public DateTime? VisionHasta { get; set; }


            public DateTime? ReaparicionHasta { get; set; }


            // =====================================================
            // ESTADOS CALCULADOS
            // =====================================================

            public bool PowerActivo =>
                PowerHasta.HasValue &&
                PowerHasta.Value >
                DateTime.UtcNow;


            public bool EscudoActivo =>
                EscudoHasta.HasValue &&
                EscudoHasta.Value >
                DateTime.UtcNow;


            public bool DoblePuntajeActivo =>
                DoblePuntajeHasta.HasValue &&
                DoblePuntajeHasta.Value >
                DateTime.UtcNow;


            public bool VelocidadExtraActiva =>
                VelocidadHasta.HasValue &&
                VelocidadHasta.Value >
                DateTime.UtcNow;


            public bool FuerzaActiva =>
                FuerzaHasta.HasValue &&
                FuerzaHasta.Value >
                DateTime.UtcNow;


            public bool Congelado =>
                CongeladoHasta.HasValue &&
                CongeladoHasta.Value >
                DateTime.UtcNow;


            public bool VisionActiva =>
                VisionHasta.HasValue &&
                VisionHasta.Value >
                DateTime.UtcNow;
        }


        // =========================================================
        // POSICIÓN
        // =========================================================

        private readonly record struct Posicion(
            int X,
            int Y
        );
    }


    // =============================================================
    // DTO - MOVIMIENTO
    // =============================================================

    public class MovimientoJuegoDTO
    {
        public int PartidaId { get; set; }


        public int ParticipanteId { get; set; }


        public int UsuarioId { get; set; }


        public string Direccion { get; set; } =
            string.Empty;
    }


    // =============================================================
    // DTO - RESPUESTA DE MOVIMIENTO
    // =============================================================

    public class MovimientoJuegoRespuestaDTO
    {
        public bool MovimientoRealizado { get; set; }


        public string Mensaje { get; set; } =
            string.Empty;


        public JuegoRespuestaDTO? Estado { get; set; }
    }


    // =============================================================
    // DTO - FINALIZACIÓN
    // =============================================================

    public class FinalizarJuegoRespuestaDTO
    {
        public bool Guardado { get; set; }


        public string Mensaje { get; set; } =
            string.Empty;


        public JuegoRespuestaDTO? Estado { get; set; }
    }


    // =============================================================
    // DTO - ESTADO GENERAL
    // =============================================================

    public class JuegoRespuestaDTO
    {
        public int PartidaId { get; set; }


        public int SalaId { get; set; }


        public int MapaId { get; set; }


        public int DificultadId { get; set; }


        public string EstadoPartida { get; set; } =
            string.Empty;


        public int DuracionSegundos { get; set; }


        public int TiempoRestante { get; set; }


        public bool PartidaFinalizada { get; set; }


        public string EquipoGanador { get; set; } =
            string.Empty;


        public string MensajeFinal { get; set; } =
            string.Empty;


        public int PuntosPacMan { get; set; }


        public int PuntosVillanos { get; set; }


        public int OroPacMan { get; set; }


        public int OroVillanos { get; set; }


        public int MonedasIniciales { get; set; }


        public int MonedasRestantes { get; set; }


        public List<string> Mapa { get; set; } =
            new();


        public List<string> CeldasConsumidas { get; set; } =
            new();


        public List<JugadorJuegoRespuestaDTO> Jugadores { get; set; } =
            new();
    }


    // =============================================================
    // DTO - JUGADOR
    // =============================================================

    public class JugadorJuegoRespuestaDTO
    {
        public int ParticipanteId { get; set; }


        public int? UsuarioId { get; set; }


        public string NombreUsuario { get; set; } =
            string.Empty;


        public int RolId { get; set; }


        public string Rol { get; set; } =
            string.Empty;


        public string Equipo { get; set; } =
            string.Empty;


        // =========================================================
        // SKIN
        // =========================================================



        public string NombreSkin { get; set; } =
            string.Empty;


        public string ClaseSkin { get; set; } =
            string.Empty;


        public bool EsBot { get; set; }


        public int PosicionX { get; set; }


        public int PosicionY { get; set; }


        public string Direccion { get; set; } =
            string.Empty;


        public int Puntos { get; set; }


        public int OroGanado { get; set; }


        public int FrutasConsumidas { get; set; }


        public int Vidas { get; set; }


        public bool Vivo { get; set; }


        public bool PuedeMoverse { get; set; }


        public string EstadoJugador { get; set; } =
            string.Empty;


        // =========================================================
        // POWER PELLET
        // =========================================================

        public bool PowerActivo { get; set; }


        public int SegundosPower { get; set; }


        // =========================================================
        // ESCUDO
        // =========================================================

        public bool EscudoActivo { get; set; }


        public int SegundosEscudo { get; set; }


        // =========================================================
        // DOBLE PUNTAJE
        // =========================================================

        public bool DoblePuntajeActivo { get; set; }


        public int SegundosDoblePuntaje { get; set; }


        // =========================================================
        // VELOCIDAD
        // =========================================================

        public bool VelocidadExtraActiva { get; set; }


        public int SegundosVelocidad { get; set; }


        // =========================================================
        // FUERZA
        // =========================================================

        public bool FuerzaActiva { get; set; }


        public int SegundosFuerza { get; set; }


        // =========================================================
        // CONGELAMIENTO
        // =========================================================

        public bool Congelado { get; set; }


        public int SegundosCongelado { get; set; }


        // =========================================================
        // VISIÓN
        // =========================================================

        public bool VisionActiva { get; set; }


        public int SegundosVision { get; set; }


        // =========================================================
        // REAPARICIÓN
        // =========================================================

        public int SegundosReaparicion { get; set; }
    }

}