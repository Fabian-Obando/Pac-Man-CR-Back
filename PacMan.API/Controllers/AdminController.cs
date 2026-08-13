using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.Helpers;
using System.Collections.Concurrent;
using System.Security.Cryptography;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly VentasContext _context;
        private readonly ILogger<AdminController> _logger;

        // =========================================================
        // ADMINISTRADOR MAESTRO
        // =========================================================

        private const string CorreoAdministrador =
            "pacmancr.game@gmail.com";

        private static readonly TimeSpan DuracionSesion =
            TimeSpan.FromHours(8);

        private static readonly ConcurrentDictionary<
            string,
            SesionAdminInterna
        > SesionesAdmin = new();


        // =========================================================
        // CONSTRUCTOR
        // =========================================================

        public AdminController(
            VentasContext context,
            ILogger<AdminController> logger
        )
        {
            _context = context;
            _logger = logger;
        }


        // =========================================================
        // POST: api/Admin/Sesion
        // =========================================================

        [HttpPost("Sesion")]
        public async Task<ActionResult<AdminSesionRespuestaDTO>>
            CrearSesion(
                [FromBody] AdminLoginDTO request
            )
        {
            if (request == null)
            {
                return BadRequest(
                    "Debe enviar las credenciales administrativas."
                );
            }

            string correo =
                NormalizarCorreo(
                    request.Correo
                );

            string contrasena =
                request.Contrasena
                ?? string.Empty;

            if (
                string.IsNullOrWhiteSpace(correo)
                ||
                string.IsNullOrWhiteSpace(contrasena)
            )
            {
                return BadRequest(
                    "Correo y contraseña son obligatorios."
                );
            }

            if (
                !EsCorreoAdministrador(
                    correo
                )
            )
            {
                return Unauthorized(
                    "Las credenciales administrativas son incorrectas."
                );
            }

            var usuario =
                await _context.Usuarios
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        x =>
                            x.Correo.ToLower() ==
                            correo
                    );

            if (usuario == null)
            {
                return Unauthorized(
                    "Las credenciales administrativas son incorrectas."
                );
            }

            if (
                !EsCuentaActiva(
                    usuario.EstadoCuenta
                )
            )
            {
                return StatusCode(
                    StatusCodes.Status403Forbidden,
                    "La cuenta administrativa no se encuentra activa."
                );
            }

            string hashRecibido =
                SeguridadHelper
                    .GenerarHashSHA256(
                        contrasena
                    );

            if (
                !HashesCoinciden(
                    usuario.ContrasenaHash,
                    hashRecibido
                )
            )
            {
                return Unauthorized(
                    "Las credenciales administrativas son incorrectas."
                );
            }

            LimpiarSesionesVencidas();

            // Cerrar cualquier sesión anterior de la cuenta maestra.
            foreach (
                var sesion
                in SesionesAdmin.ToArray()
            )
            {
                if (
                    sesion.Value.UsuarioId ==
                    usuario.UsuarioId
                )
                {
                    SesionesAdmin.TryRemove(
                        sesion.Key,
                        out _
                    );
                }
            }

            string token =
                CrearTokenSeguro();

            DateTime venceUtc =
                DateTime.UtcNow.Add(
                    DuracionSesion
                );

            SesionesAdmin[token] =
                new SesionAdminInterna
                {
                    UsuarioId =
                        usuario.UsuarioId,

                    Correo =
                        usuario.Correo,

                    CreadaUtc =
                        DateTime.UtcNow,

                    VenceUtc =
                        venceUtc
                };

            _logger.LogInformation(
                "Sesión administrativa iniciada para UsuarioId {UsuarioId}.",
                usuario.UsuarioId
            );

            return Ok(
                new AdminSesionRespuestaDTO
                {
                    Token =
                        token,

                    UsuarioId =
                        usuario.UsuarioId,

                    NombreUsuario =
                        usuario.NombreUsuario,

                    Correo =
                        usuario.Correo,

                    VenceUtc =
                        venceUtc
                }
            );
        }


        // =========================================================
        // DELETE: api/Admin/Sesion
        // =========================================================

        [HttpDelete("Sesion")]
        public IActionResult CerrarSesion()
        {
            string? token =
                ObtenerTokenHeader();

            if (
                !string.IsNullOrWhiteSpace(
                    token
                )
            )
            {
                SesionesAdmin.TryRemove(
                    token,
                    out _
                );
            }

            return Ok(
                new
                {
                    mensaje =
                        "Sesión administrativa cerrada."
                }
            );
        }


        // =========================================================
        // GET: api/Admin/ValidarSesion
        // =========================================================

        [HttpGet("ValidarSesion")]
        public async Task<IActionResult> ValidarSesion()
        {
            var sesion =
                await ObtenerSesionAdminValida();

            if (sesion == null)
            {
                return Unauthorized(
                    "La sesión administrativa no es válida o venció."
                );
            }

            return Ok(
                new
                {
                    valida = true,

                    usuarioId =
                        sesion.UsuarioId,

                    correo =
                        sesion.Correo,

                    venceUtc =
                        sesion.VenceUtc
                }
            );
        }


        // =========================================================
        // GET: api/Admin/Identidad
        //
        // INFORMACIÓN VISUAL DEL CENTRO ADMINISTRATIVO
        // =========================================================

        [HttpGet("Identidad")]
        public async Task<IActionResult> ObtenerIdentidad()
        {
            if (
                !await TienePermisoAdmin()
            )
            {
                return Unauthorized(
                    "Sesión administrativa no válida."
                );
            }

            return Ok(
                new
                {
                    nombreJuego =
                        "PAC-MAN CR",

                    nombreSistema =
                        "Centro de Administración",

                    subtitulo =
                        "Sistema de Control y Monitoreo",

                    correoAdministrador =
                        CorreoAdministrador,

                    /*
                     * Esta ruta será utilizada en Angular.
                     * El archivo se colocará posteriormente en:
                     *
                     * src/assets/img/pacman-cr-logo.png
                     */
                    logo =
                        "assets/img/pacman-cr-logo.png"
                }
            );
        }


        // =========================================================
        // GET: api/Admin/Resumen
        // =========================================================

        [HttpGet("Resumen")]
        public async Task<ActionResult<AdminResumenDTO>>
            ObtenerResumen()
        {
            if (
                !await TienePermisoAdmin()
            )
            {
                return Unauthorized(
                    "Sesión administrativa no válida."
                );
            }

            DateTime hoyUtc =
                DateTime.UtcNow.Date;

            DateTime hace24Horas =
                DateTime.UtcNow.AddHours(-24);

            int totalUsuarios =
                await _context.Usuarios
                    .AsNoTracking()
                    .CountAsync(
                        x =>
                            x.Correo.ToLower() !=
                            CorreoAdministrador
                    );

            int usuariosActivos =
                await _context.Usuarios
                    .AsNoTracking()
                    .CountAsync(
                        x =>
                            x.Correo.ToLower() !=
                                CorreoAdministrador
                            &&
                            x.EstadoCuenta.ToLower() ==
                                "activo"
                    );

            int nuevosHoy =
                await _context.Usuarios
                    .AsNoTracking()
                    .CountAsync(
                        x =>
                            x.Correo.ToLower() !=
                                CorreoAdministrador
                            &&
                            x.FechaRegistro >=
                                hoyUtc
                    );

            int accesos24Horas =
                await (
                    from acceso
                    in _context.HistorialAccesos.AsNoTracking()

                    join usuario
                    in _context.Usuarios.AsNoTracking()

                    on acceso.UsuarioId
                    equals usuario.UsuarioId

                    where
                        usuario.Correo.ToLower() !=
                            CorreoAdministrador
                        &&
                        acceso.FechaIngreso >=
                            hace24Horas

                    select acceso.AccesoId
                )
                .CountAsync();

            int totalPartidas =
                await _context.Partidas
                    .AsNoTracking()
                    .CountAsync();

            int partidasFinalizadas =
                await _context.Partidas
                    .AsNoTracking()
                    .CountAsync(
                        x =>
                            x.EstadoPartida ==
                            "Finalizada"
                    );

            int partidasEnCurso =
                await _context.Partidas
                    .AsNoTracking()
                    .CountAsync(
                        x =>
                            x.EstadoPartida ==
                            "EnCurso"
                            ||
                            x.EstadoPartida ==
                            "Jugando"
                    );

            int reportesPendientes =
                await _context.ReportesJugadors
                    .AsNoTracking()
                    .CountAsync(
                        x =>
                            x.Estado ==
                            "Pendiente"
                    );

            int totalSkinsCompradas =
                await _context.UsuarioSkins
                    .AsNoTracking()
                    .CountAsync();

            long oroActualJugadores =
                await _context.Usuarios
                    .AsNoTracking()
                    .Where(
                        x =>
                            x.Correo.ToLower() !=
                            CorreoAdministrador
                    )
                    .SumAsync(
                        x =>
                            (long)x.OroActual
                    );

            long oroGanadoHistorico =
                await _context.EstadisticasJugadors
                    .AsNoTracking()
                    .SumAsync(
                        x =>
                            (long)x.OroGanado
                    );

            var transacciones =
                await _context.TransaccionesOros
                    .AsNoTracking()
                    .Select(
                        x =>
                            new
                            {
                                x.Cantidad,
                                x.TipoMovimiento
                            }
                    )
                    .ToListAsync();

            long oroGastadoHistorico =
                transacciones
                    .Where(
                        x =>
                            EsMovimientoGasto(
                                x.TipoMovimiento,
                                x.Cantidad
                            )
                    )
                    .Sum(
                        x =>
                            Math.Abs(
                                (long)x.Cantidad
                            )
                    );

            return Ok(
                new AdminResumenDTO
                {
                    TotalUsuarios =
                        totalUsuarios,

                    UsuariosActivos =
                        usuariosActivos,

                    NuevosUsuariosHoy =
                        nuevosHoy,

                    AccesosUltimas24Horas =
                        accesos24Horas,

                    TotalPartidas =
                        totalPartidas,

                    PartidasFinalizadas =
                        partidasFinalizadas,

                    PartidasEnCurso =
                        partidasEnCurso,

                    ReportesPendientes =
                        reportesPendientes,

                    TotalSkinsCompradas =
                        totalSkinsCompradas,

                    OroActualJugadores =
                        oroActualJugadores,

                    OroGanadoHistorico =
                        oroGanadoHistorico,

                    OroGastadoHistorico =
                        oroGastadoHistorico
                }
            );
        }


        // =========================================================
        // GET: api/Admin/Usuarios
        // =========================================================

        [HttpGet("Usuarios")]
        public async Task<ActionResult<List<AdminUsuarioDTO>>>
            ObtenerUsuarios(
                [FromQuery] string? buscar = null,
                [FromQuery] string? estado = null
            )
        {
            if (
                !await TienePermisoAdmin()
            )
            {
                return Unauthorized(
                    "Sesión administrativa no válida."
                );
            }

            var consulta =
                _context.Usuarios
                    .AsNoTracking()
                    .Where(
                        x =>
                            x.Correo.ToLower() !=
                            CorreoAdministrador
                    );

            if (
                !string.IsNullOrWhiteSpace(
                    buscar
                )
            )
            {
                string texto =
                    buscar
                        .Trim()
                        .ToLower();

                consulta =
                    consulta.Where(
                        x =>
                            x.NombreUsuario
                                .ToLower()
                                .Contains(texto)
                            ||
                            x.Correo
                                .ToLower()
                                .Contains(texto)
                    );
            }

            if (
                !string.IsNullOrWhiteSpace(
                    estado
                )
            )
            {
                string estadoFiltro =
                    estado
                        .Trim()
                        .ToLower();

                consulta =
                    consulta.Where(
                        x =>
                            x.EstadoCuenta
                                .ToLower() ==
                            estadoFiltro
                    );
            }

            var usuarios =
                await consulta
                    .OrderByDescending(
                        x =>
                            x.UltimoAcceso
                    )
                    .ThenBy(
                        x =>
                            x.NombreUsuario
                    )
                    .Select(
                        x =>
                            new AdminUsuarioDTO
                            {
                                UsuarioId =
                                    x.UsuarioId,

                                NombreUsuario =
                                    x.NombreUsuario,

                                Correo =
                                    x.Correo,

                                FotoPerfil =
                                    x.FotoPerfil,

                                Nivel =
                                    x.Nivel,

                                OroActual =
                                    x.OroActual,

                                EstadoCuenta =
                                    x.EstadoCuenta,

                                FechaRegistro =
                                    x.FechaRegistro,

                                UltimoAcceso =
                                    x.UltimoAcceso
                            }
                    )
                    .ToListAsync();

            return Ok(
                usuarios
            );
        }


        // =========================================================
        // GET: api/Admin/Usuarios/{usuarioId}
        // =========================================================

        [HttpGet("Usuarios/{usuarioId:int}")]
        public async Task<ActionResult<AdminUsuarioDetalleDTO>>
            ObtenerUsuario(
                int usuarioId
            )
        {
            if (
                !await TienePermisoAdmin()
            )
            {
                return Unauthorized(
                    "Sesión administrativa no válida."
                );
            }

            var usuario =
                await _context.Usuarios
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        x =>
                            x.UsuarioId ==
                            usuarioId
                    );

            if (usuario == null)
            {
                return NotFound(
                    "Jugador no encontrado."
                );
            }

            if (
                EsCorreoAdministrador(
                    usuario.Correo
                )
            )
            {
                return BadRequest(
                    "La cuenta maestra no forma parte de los jugadores."
                );
            }

            var estadistica =
                await _context.EstadisticasJugadors
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        x =>
                            x.UsuarioId ==
                            usuarioId
                    );

            var ranking =
                await _context.RankingGlobals
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        x =>
                            x.UsuarioId ==
                            usuarioId
                    );

            var transacciones =
                await _context.TransaccionesOros
                    .AsNoTracking()
                    .Where(
                        x =>
                            x.UsuarioId ==
                            usuarioId
                    )
                    .OrderByDescending(
                        x =>
                            x.FechaMovimiento
                    )
                    .Select(
                        x =>
                            new AdminTransaccionDTO
                            {
                                TransaccionId =
                                    x.TransaccionId,

                                UsuarioId =
                                    x.UsuarioId,

                                NombreUsuario =
                                    usuario.NombreUsuario,

                                Cantidad =
                                    x.Cantidad,

                                TipoMovimiento =
                                    x.TipoMovimiento,

                                Descripcion =
                                    x.Descripcion,

                                FechaMovimiento =
                                    x.FechaMovimiento
                            }
                    )
                    .Take(100)
                    .ToListAsync();

            var accesos =
                await _context.HistorialAccesos
                    .AsNoTracking()
                    .Where(
                        x =>
                            x.UsuarioId ==
                            usuarioId
                    )
                    .OrderByDescending(
                        x =>
                            x.FechaIngreso
                    )
                    .Select(
                        x =>
                            new AdminAccesoDTO
                            {
                                AccesoId =
                                    x.AccesoId,

                                UsuarioId =
                                    x.UsuarioId,

                                NombreUsuario =
                                    usuario.NombreUsuario,

                                FechaIngreso =
                                    x.FechaIngreso,

                                DireccionIp =
                                    x.DireccionIp,

                                Dispositivo =
                                    x.Dispositivo,

                                SistemaOperativo =
                                    x.SistemaOperativo
                            }
                    )
                    .Take(50)
                    .ToListAsync();

            var resultados =
                await _context.ResultadoPartida
                    .AsNoTracking()
                    .Where(
                        x =>
                            x.UsuarioId ==
                            usuarioId
                    )
                    .OrderByDescending(
                        x =>
                            x.FechaRegistro
                    )
                    .Select(
                        x =>
                            new AdminResultadoDTO
                            {
                                ResultadoId =
                                    x.ResultadoId,

                                PartidaId =
                                    x.PartidaId,

                                UsuarioId =
                                    x.UsuarioId,

                                RolId =
                                    x.RolId,

                                PosicionFinal =
                                    x.PosicionFinal,

                                PuntosObtenidos =
                                    x.PuntosObtenidos,

                                OroGanado =
                                    x.OroGanado,

                                FechaRegistro =
                                    x.FechaRegistro
                            }
                    )
                    .Take(100)
                    .ToListAsync();

            var skins =
                await _context.UsuarioSkins
                    .AsNoTracking()
                    .Include(
                        x =>
                            x.Skin
                    )
                    .Where(
                        x =>
                            x.UsuarioId ==
                            usuarioId
                    )
                    .OrderByDescending(
                        x =>
                            x.FechaObtencion
                    )
                    .Select(
                        x =>
                            new AdminUsuarioSkinDTO
                            {
                                UsuarioSkinId =
                                    x.UsuarioSkinId,

                                SkinId =
                                    x.SkinId,

                                NombreSkin =
                                    x.Skin.NombreSkin,

                                TipoPersonaje =
                                    x.Skin.TipoPersonaje,

                                PrecioOro =
                                    x.Skin.PrecioOro,

                                Equipada =
                                    x.Equipada,

                                FechaObtencion =
                                    x.FechaObtencion
                            }
                    )
                    .ToListAsync();

            long oroGastado =
                transacciones
                    .Where(
                        x =>
                            EsMovimientoGasto(
                                x.TipoMovimiento,
                                x.Cantidad
                            )
                    )
                    .Sum(
                        x =>
                            Math.Abs(
                                (long)x.Cantidad
                            )
                    );

            return Ok(
                new AdminUsuarioDetalleDTO
                {
                    UsuarioId =
                        usuario.UsuarioId,

                    NombreUsuario =
                        usuario.NombreUsuario,

                    Correo =
                        usuario.Correo,

                    FotoPerfil =
                        usuario.FotoPerfil,

                    Nivel =
                        usuario.Nivel,

                    OroActual =
                        usuario.OroActual,

                    EstadoCuenta =
                        usuario.EstadoCuenta,

                    FechaRegistro =
                        usuario.FechaRegistro,

                    UltimoAcceso =
                        usuario.UltimoAcceso,

                    PartidasJugadas =
                        estadistica?.PartidasJugadas
                        ?? 0,

                    PartidasGanadas =
                        estadistica?.PartidasGanadas
                        ?? 0,

                    PartidasPerdidas =
                        estadistica?.PartidasPerdidas
                        ?? 0,

                    FrutasConsumidas =
                        estadistica?.FrutasConsumidas
                        ?? 0,

                    OroGanadoHistorico =
                        estadistica?.OroGanado
                        ?? 0,

                    OroGastadoHistorico =
                        oroGastado,

                    PuntosRanking =
                        ranking?.Puntos
                        ?? 0,

                    PosicionRanking =
                        ranking?.PosicionActual,

                    Accesos =
                        accesos,

                    Transacciones =
                        transacciones,

                    Resultados =
                        resultados,

                    Skins =
                        skins
                }
            );
        }


        // =========================================================
        // PUT: api/Admin/Usuarios/{usuarioId}/Estado
        // =========================================================

        [HttpPut("Usuarios/{usuarioId:int}/Estado")]
        public async Task<IActionResult> CambiarEstadoUsuario(
            int usuarioId,
            [FromBody] AdminCambiarEstadoUsuarioDTO request
        )
        {
            if (
                !await TienePermisoAdmin()
            )
            {
                return Unauthorized(
                    "Sesión administrativa no válida."
                );
            }

            if (
                request == null
                ||
                string.IsNullOrWhiteSpace(
                    request.Estado
                )
            )
            {
                return BadRequest(
                    "Debe indicar el nuevo estado."
                );
            }

            string estado =
                NormalizarEstado(
                    request.Estado
                );

            if (
                estado != "Activo"
                &&
                estado != "Inactivo"
                &&
                estado != "Bloqueado"
            )
            {
                return BadRequest(
                    "Los estados permitidos son Activo, Inactivo o Bloqueado."
                );
            }

            var usuario =
                await _context.Usuarios
                    .FirstOrDefaultAsync(
                        x =>
                            x.UsuarioId ==
                            usuarioId
                    );

            if (usuario == null)
            {
                return NotFound(
                    "Jugador no encontrado."
                );
            }

            if (
                EsCorreoAdministrador(
                    usuario.Correo
                )
            )
            {
                return BadRequest(
                    "La cuenta administrativa no puede modificarse desde este módulo."
                );
            }

            usuario.EstadoCuenta =
                estado;

            await _context.SaveChangesAsync();

            return Ok(
                new
                {
                    mensaje =
                        $"Estado actualizado a {estado}.",

                    usuarioId =
                        usuario.UsuarioId,

                    estado =
                        usuario.EstadoCuenta
                }
            );
        }


        // =========================================================
        // GET: api/Admin/Accesos
        // =========================================================

        [HttpGet("Accesos")]
        public async Task<ActionResult<List<AdminAccesoDTO>>>
            ObtenerAccesos(
                [FromQuery] int limite = 100
            )
        {
            if (
                !await TienePermisoAdmin()
            )
            {
                return Unauthorized(
                    "Sesión administrativa no válida."
                );
            }

            limite =
                Math.Clamp(
                    limite,
                    1,
                    500
                );

            var accesos =
                await (
                    from acceso
                    in _context.HistorialAccesos.AsNoTracking()

                    join usuario
                    in _context.Usuarios.AsNoTracking()

                    on acceso.UsuarioId
                    equals usuario.UsuarioId

                    where
                        usuario.Correo.ToLower() !=
                        CorreoAdministrador

                    orderby
                        acceso.FechaIngreso descending

                    select
                        new AdminAccesoDTO
                        {
                            AccesoId =
                                acceso.AccesoId,

                            UsuarioId =
                                acceso.UsuarioId,

                            NombreUsuario =
                                usuario.NombreUsuario,

                            FechaIngreso =
                                acceso.FechaIngreso,

                            DireccionIp =
                                acceso.DireccionIp,

                            Dispositivo =
                                acceso.Dispositivo,

                            SistemaOperativo =
                                acceso.SistemaOperativo
                        }
                )
                .Take(limite)
                .ToListAsync();

            return Ok(
                accesos
            );
        }


        // =========================================================
        // GET: api/Admin/Partidas
        // =========================================================

        [HttpGet("Partidas")]
        public async Task<ActionResult<List<AdminPartidaDTO>>>
            ObtenerPartidas(
                [FromQuery] int limite = 100
            )
        {
            if (
                !await TienePermisoAdmin()
            )
            {
                return Unauthorized(
                    "Sesión administrativa no válida."
                );
            }

            limite =
                Math.Clamp(
                    limite,
                    1,
                    500
                );

            var partidas =
                await _context.Partidas
                    .AsNoTracking()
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
                            x.Sala
                    )
                    .OrderByDescending(
                        x =>
                            x.FechaInicio
                    )
                    .Select(
                        x =>
                            new AdminPartidaDTO
                            {
                                PartidaId =
                                    x.PartidaId,

                                SalaId =
                                    x.SalaId,

                                CodigoSala =
                                    x.Sala.CodigoSala,

                                MapaId =
                                    x.MapaId,

                                NombreMapa =
                                    x.Mapa.NombreMapa,

                                DificultadId =
                                    x.DificultadId,

                                NombreDificultad =
                                    x.Dificultad.NombreDificultad,

                                EstadoPartida =
                                    x.EstadoPartida,

                                FechaInicio =
                                    x.FechaInicio,

                                FechaFin =
                                    x.FechaFin,

                                GanadorId =
                                    x.GanadorId
                            }
                    )
                    .Take(limite)
                    .ToListAsync();

            return Ok(
                partidas
            );
        }


        // =========================================================
        // GET: api/Admin/Transacciones
        // =========================================================

        [HttpGet("Transacciones")]
        public async Task<ActionResult<List<AdminTransaccionDTO>>>
            ObtenerTransacciones(
                [FromQuery] int limite = 200
            )
        {
            if (
                !await TienePermisoAdmin()
            )
            {
                return Unauthorized(
                    "Sesión administrativa no válida."
                );
            }

            limite =
                Math.Clamp(
                    limite,
                    1,
                    1000
                );

            var datos =
                await (
                    from transaccion
                    in _context.TransaccionesOros.AsNoTracking()

                    join usuario
                    in _context.Usuarios.AsNoTracking()

                    on transaccion.UsuarioId
                    equals usuario.UsuarioId

                    where
                        usuario.Correo.ToLower() !=
                        CorreoAdministrador

                    orderby
                        transaccion.FechaMovimiento descending

                    select
                        new AdminTransaccionDTO
                        {
                            TransaccionId =
                                transaccion.TransaccionId,

                            UsuarioId =
                                transaccion.UsuarioId,

                            NombreUsuario =
                                usuario.NombreUsuario,

                            Cantidad =
                                transaccion.Cantidad,

                            TipoMovimiento =
                                transaccion.TipoMovimiento,

                            Descripcion =
                                transaccion.Descripcion,

                            FechaMovimiento =
                                transaccion.FechaMovimiento
                        }
                )
                .Take(limite)
                .ToListAsync();

            return Ok(
                datos
            );
        }


        // =========================================================
        // GET: api/Admin/Ranking
        // =========================================================

        [HttpGet("Ranking")]
        public async Task<ActionResult<List<AdminRankingDTO>>>
            ObtenerRanking()
        {
            if (
                !await TienePermisoAdmin()
            )
            {
                return Unauthorized(
                    "Sesión administrativa no válida."
                );
            }

            var ranking =
                await (
                    from item
                    in _context.RankingGlobals.AsNoTracking()

                    join usuario
                    in _context.Usuarios.AsNoTracking()

                    on item.UsuarioId
                    equals usuario.UsuarioId

                    where
                        usuario.Correo.ToLower() !=
                        CorreoAdministrador

                    orderby
                        item.Puntos descending

                    select
                        new AdminRankingDTO
                        {
                            RankingId =
                                item.RankingId,

                            UsuarioId =
                                item.UsuarioId,

                            NombreUsuario =
                                usuario.NombreUsuario,

                            Puntos =
                                item.Puntos,

                            PosicionActual =
                                item.PosicionActual,

                            FechaActualizacion =
                                item.FechaActualizacion
                        }
                )
                .ToListAsync();

            return Ok(
                ranking
            );
        }


        // =========================================================
        // GET: api/Admin/Reportes
        //
        // REPORTES REALIZADOS POR LOS JUGADORES
        // =========================================================

        [HttpGet("Reportes")]
        public async Task<ActionResult<List<AdminReporteDTO>>>
            ObtenerReportes()
        {
            if (
                !await TienePermisoAdmin()
            )
            {
                return Unauthorized(
                    "Sesión administrativa no válida."
                );
            }

            var reportes =
                await _context.ReportesJugadors
                    .AsNoTracking()
                    .Include(
                        x =>
                            x.UsuarioReporta
                    )
                    .Include(
                        x =>
                            x.UsuarioReportado
                    )
                    .OrderByDescending(
                        x =>
                            x.FechaReporte
                    )
                    .Select(
                        x =>
                            new AdminReporteDTO
                            {
                                ReporteId =
                                    x.ReporteId,

                                UsuarioReportaId =
                                    x.UsuarioReportaId,

                                UsuarioReporta =
                                    x.UsuarioReporta.NombreUsuario,

                                UsuarioReportadoId =
                                    x.UsuarioReportadoId,

                                UsuarioReportado =
                                    x.UsuarioReportado.NombreUsuario,

                                Motivo =
                                    x.Motivo,

                                Estado =
                                    x.Estado,

                                FechaReporte =
                                    x.FechaReporte
                            }
                    )
                    .ToListAsync();

            return Ok(
                reportes
            );
        }


        // =========================================================
        // PUT: api/Admin/Reportes/{reporteId}/Estado
        // =========================================================

        [HttpPut("Reportes/{reporteId:int}/Estado")]
        public async Task<IActionResult> CambiarEstadoReporte(
            int reporteId,
            [FromBody] AdminCambiarEstadoReporteDTO request
        )
        {
            if (
                !await TienePermisoAdmin()
            )
            {
                return Unauthorized(
                    "Sesión administrativa no válida."
                );
            }

            if (
                request == null
                ||
                string.IsNullOrWhiteSpace(
                    request.Estado
                )
            )
            {
                return BadRequest(
                    "Debe indicar un estado."
                );
            }

            string normal =
                request.Estado
                    .Trim()
                    .ToLower();

            if (
                normal != "pendiente"
                &&
                normal != "revisado"
                &&
                normal != "resuelto"
                &&
                normal != "descartado"
            )
            {
                return BadRequest(
                    "Estado de reporte no válido."
                );
            }

            var reporte =
                await _context.ReportesJugadors
                    .FirstOrDefaultAsync(
                        x =>
                            x.ReporteId ==
                            reporteId
                    );

            if (reporte == null)
            {
                return NotFound(
                    "Reporte no encontrado."
                );
            }

            reporte.Estado =
                char.ToUpper(
                    normal[0]
                )
                +
                normal[1..];

            await _context.SaveChangesAsync();

            return Ok(
                new
                {
                    mensaje =
                        "Reporte actualizado correctamente.",

                    reporteId =
                        reporte.ReporteId,

                    estado =
                        reporte.Estado
                }
            );
        }


        // =========================================================
        // GET: api/Admin/SkinsCompradas
        // =========================================================

        [HttpGet("SkinsCompradas")]
        public async Task<ActionResult<List<AdminCompraSkinDTO>>>
            ObtenerSkinsCompradas(
                [FromQuery] int limite = 200
            )
        {
            if (
                !await TienePermisoAdmin()
            )
            {
                return Unauthorized(
                    "Sesión administrativa no válida."
                );
            }

            limite =
                Math.Clamp(
                    limite,
                    1,
                    1000
                );

            var compras =
                await (
                    from usuarioSkin
                    in _context.UsuarioSkins.AsNoTracking()

                    join usuario
                    in _context.Usuarios.AsNoTracking()

                    on usuarioSkin.UsuarioId
                    equals usuario.UsuarioId

                    join skin
                    in _context.Skins.AsNoTracking()

                    on usuarioSkin.SkinId
                    equals skin.SkinId

                    where
                        usuario.Correo.ToLower() !=
                        CorreoAdministrador

                    orderby
                        usuarioSkin.FechaObtencion descending

                    select
                        new AdminCompraSkinDTO
                        {
                            UsuarioSkinId =
                                usuarioSkin.UsuarioSkinId,

                            UsuarioId =
                                usuario.UsuarioId,

                            NombreUsuario =
                                usuario.NombreUsuario,

                            SkinId =
                                skin.SkinId,

                            NombreSkin =
                                skin.NombreSkin,

                            TipoPersonaje =
                                skin.TipoPersonaje,

                            PrecioOro =
                                skin.PrecioOro,

                            Equipada =
                                usuarioSkin.Equipada,

                            FechaObtencion =
                                usuarioSkin.FechaObtencion
                        }
                )
                .Take(limite)
                .ToListAsync();

            return Ok(
                compras
            );
        }


        // =========================================================
        // =========================================================
        //
        //             REPORTES DEL SISTEMA
        //
        // =========================================================
        // =========================================================


        // =========================================================
        // GET:
        // api/Admin/ReportesSistema/Mensual?anio=2026&mes=8
        //
        // REPORTE COMPLETO MENSUAL
        // =========================================================

        [HttpGet("ReportesSistema/Mensual")]
        public async Task<ActionResult<AdminReporteMensualDTO>>
            ObtenerReporteMensual(
                [FromQuery] int anio,
                [FromQuery] int mes
            )
        {
            if (
                !await TienePermisoAdmin()
            )
            {
                return Unauthorized(
                    "Sesión administrativa no válida."
                );
            }

            if (
                !PeriodoValido(
                    anio,
                    mes
                )
            )
            {
                return BadRequest(
                    "El año o mes indicado no es válido."
                );
            }

            DateTime inicio =
                new DateTime(
                    anio,
                    mes,
                    1
                );

            DateTime fin =
                inicio.AddMonths(1);


            // =====================================================
            // USUARIOS NUEVOS
            // =====================================================

            var usuariosNuevos =
                await _context.Usuarios
                    .AsNoTracking()
                    .Where(
                        x =>
                            x.Correo.ToLower() !=
                                CorreoAdministrador
                            &&
                            x.FechaRegistro >=
                                inicio
                            &&
                            x.FechaRegistro <
                                fin
                    )
                    .OrderBy(
                        x =>
                            x.FechaRegistro
                    )
                    .Select(
                        x =>
                            new AdminUsuarioDTO
                            {
                                UsuarioId =
                                    x.UsuarioId,

                                NombreUsuario =
                                    x.NombreUsuario,

                                Correo =
                                    x.Correo,

                                FotoPerfil =
                                    x.FotoPerfil,

                                Nivel =
                                    x.Nivel,

                                OroActual =
                                    x.OroActual,

                                EstadoCuenta =
                                    x.EstadoCuenta,

                                FechaRegistro =
                                    x.FechaRegistro,

                                UltimoAcceso =
                                    x.UltimoAcceso
                            }
                    )
                    .ToListAsync();


            // =====================================================
            // ACCESOS DEL MES
            // =====================================================

            var accesos =
                await (
                    from acceso
                    in _context.HistorialAccesos.AsNoTracking()

                    join usuario
                    in _context.Usuarios.AsNoTracking()

                    on acceso.UsuarioId
                    equals usuario.UsuarioId

                    where
                        usuario.Correo.ToLower() !=
                            CorreoAdministrador
                        &&
                        acceso.FechaIngreso >=
                            inicio
                        &&
                        acceso.FechaIngreso <
                            fin

                    orderby
                        acceso.FechaIngreso descending

                    select
                        new AdminAccesoDTO
                        {
                            AccesoId =
                                acceso.AccesoId,

                            UsuarioId =
                                acceso.UsuarioId,

                            NombreUsuario =
                                usuario.NombreUsuario,

                            FechaIngreso =
                                acceso.FechaIngreso,

                            DireccionIp =
                                acceso.DireccionIp,

                            Dispositivo =
                                acceso.Dispositivo,

                            SistemaOperativo =
                                acceso.SistemaOperativo
                        }
                )
                .ToListAsync();


            // =====================================================
            // PARTIDAS DEL MES
            // =====================================================

            var partidas =
                await _context.Partidas
                    .AsNoTracking()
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
                            x.Sala
                    )
                    .Where(
                        x =>
                            x.FechaInicio.HasValue
                            &&
                            x.FechaInicio.Value >=
                                inicio
                            &&
                            x.FechaInicio.Value <
                                fin
                    )
                    .OrderByDescending(
                        x =>
                            x.FechaInicio
                    )
                    .Select(
                        x =>
                            new AdminPartidaDTO
                            {
                                PartidaId =
                                    x.PartidaId,

                                SalaId =
                                    x.SalaId,

                                CodigoSala =
                                    x.Sala.CodigoSala,

                                MapaId =
                                    x.MapaId,

                                NombreMapa =
                                    x.Mapa.NombreMapa,

                                DificultadId =
                                    x.DificultadId,

                                NombreDificultad =
                                    x.Dificultad.NombreDificultad,

                                EstadoPartida =
                                    x.EstadoPartida,

                                FechaInicio =
                                    x.FechaInicio,

                                FechaFin =
                                    x.FechaFin,

                                GanadorId =
                                    x.GanadorId
                            }
                    )
                    .ToListAsync();


            // =====================================================
            // MOVIMIENTOS DE ORO
            // =====================================================

            var transacciones =
                await (
                    from transaccion
                    in _context.TransaccionesOros.AsNoTracking()

                    join usuario
                    in _context.Usuarios.AsNoTracking()

                    on transaccion.UsuarioId
                    equals usuario.UsuarioId

                    where
                        usuario.Correo.ToLower() !=
                            CorreoAdministrador
                        &&
                        transaccion.FechaMovimiento >=
                            inicio
                        &&
                        transaccion.FechaMovimiento <
                            fin

                    orderby
                        transaccion.FechaMovimiento descending

                    select
                        new AdminTransaccionDTO
                        {
                            TransaccionId =
                                transaccion.TransaccionId,

                            UsuarioId =
                                transaccion.UsuarioId,

                            NombreUsuario =
                                usuario.NombreUsuario,

                            Cantidad =
                                transaccion.Cantidad,

                            TipoMovimiento =
                                transaccion.TipoMovimiento,

                            Descripcion =
                                transaccion.Descripcion,

                            FechaMovimiento =
                                transaccion.FechaMovimiento
                        }
                )
                .ToListAsync();


            // =====================================================
            // SKINS OBTENIDAS
            // =====================================================

            var skins =
                await (
                    from usuarioSkin
                    in _context.UsuarioSkins.AsNoTracking()

                    join usuario
                    in _context.Usuarios.AsNoTracking()

                    on usuarioSkin.UsuarioId
                    equals usuario.UsuarioId

                    join skin
                    in _context.Skins.AsNoTracking()

                    on usuarioSkin.SkinId
                    equals skin.SkinId

                    where
                        usuario.Correo.ToLower() !=
                            CorreoAdministrador
                        &&
                        usuarioSkin.FechaObtencion >=
                            inicio
                        &&
                        usuarioSkin.FechaObtencion <
                            fin

                    orderby
                        usuarioSkin.FechaObtencion descending

                    select
                        new AdminCompraSkinDTO
                        {
                            UsuarioSkinId =
                                usuarioSkin.UsuarioSkinId,

                            UsuarioId =
                                usuario.UsuarioId,

                            NombreUsuario =
                                usuario.NombreUsuario,

                            SkinId =
                                skin.SkinId,

                            NombreSkin =
                                skin.NombreSkin,

                            TipoPersonaje =
                                skin.TipoPersonaje,

                            PrecioOro =
                                skin.PrecioOro,

                            Equipada =
                                usuarioSkin.Equipada,

                            FechaObtencion =
                                usuarioSkin.FechaObtencion
                        }
                )
                .ToListAsync();


            // =====================================================
            // RESULTADOS
            // =====================================================

            var resultados =
                await (
                    from resultado
                    in _context.ResultadoPartida.AsNoTracking()

                    join usuario
                    in _context.Usuarios.AsNoTracking()

                    on resultado.UsuarioId
                    equals usuario.UsuarioId

                    where
                        usuario.Correo.ToLower() !=
                            CorreoAdministrador
                        &&
                        resultado.FechaRegistro >=
                            inicio
                        &&
                        resultado.FechaRegistro <
                            fin

                    orderby
                        resultado.FechaRegistro descending

                    select
                        new AdminResultadoReporteDTO
                        {
                            ResultadoId =
                                resultado.ResultadoId,

                            PartidaId =
                                resultado.PartidaId,

                            UsuarioId =
                                resultado.UsuarioId,

                            NombreUsuario =
                                usuario.NombreUsuario,

                            RolId =
                                resultado.RolId,

                            PosicionFinal =
                                resultado.PosicionFinal,

                            PuntosObtenidos =
                                resultado.PuntosObtenidos,

                            OroGanado =
                                resultado.OroGanado,

                            FechaRegistro =
                                resultado.FechaRegistro
                        }
                )
                .ToListAsync();


            // =====================================================
            // REPORTES / MODERACIÓN
            // =====================================================

            var reportes =
                await _context.ReportesJugadors
                    .AsNoTracking()
                    .Include(
                        x =>
                            x.UsuarioReporta
                    )
                    .Include(
                        x =>
                            x.UsuarioReportado
                    )
                    .Where(
                        x =>
                            x.FechaReporte >=
                                inicio
                            &&
                            x.FechaReporte <
                                fin
                    )
                    .OrderByDescending(
                        x =>
                            x.FechaReporte
                    )
                    .Select(
                        x =>
                            new AdminReporteDTO
                            {
                                ReporteId =
                                    x.ReporteId,

                                UsuarioReportaId =
                                    x.UsuarioReportaId,

                                UsuarioReporta =
                                    x.UsuarioReporta.NombreUsuario,

                                UsuarioReportadoId =
                                    x.UsuarioReportadoId,

                                UsuarioReportado =
                                    x.UsuarioReportado.NombreUsuario,

                                Motivo =
                                    x.Motivo,

                                Estado =
                                    x.Estado,

                                FechaReporte =
                                    x.FechaReporte
                            }
                    )
                    .ToListAsync();


            // =====================================================
            // TOP JUGADORES DEL MES
            // =====================================================

            var topJugadores =
                resultados
                    .GroupBy(
                        x =>
                            new
                            {
                                x.UsuarioId,
                                x.NombreUsuario
                            }
                    )
                    .Select(
                        grupo =>
                            new AdminTopJugadorPeriodoDTO
                            {
                                UsuarioId =
                                    grupo.Key.UsuarioId,

                                NombreUsuario =
                                    grupo.Key.NombreUsuario,

                                PartidasJugadas =
                                    grupo
                                        .Select(
                                            x =>
                                                x.PartidaId
                                        )
                                        .Distinct()
                                        .Count(),

                                PuntosObtenidos =
                                    grupo.Sum(
                                        x =>
                                            x.PuntosObtenidos
                                    ),

                                OroGanado =
                                    grupo.Sum(
                                        x =>
                                            x.OroGanado
                                    )
                            }
                    )
                    .OrderByDescending(
                        x =>
                            x.PuntosObtenidos
                    )
                    .ThenByDescending(
                        x =>
                            x.OroGanado
                    )
                    .Take(10)
                    .ToList();


            // =====================================================
            // TOTALES
            // =====================================================

            long oroGanado =
                resultados.Sum(
                    x =>
                        (long)x.OroGanado
                );

            long oroGastado =
                transacciones
                    .Where(
                        x =>
                            EsMovimientoGasto(
                                x.TipoMovimiento,
                                x.Cantidad
                            )
                    )
                    .Sum(
                        x =>
                            Math.Abs(
                                (long)x.Cantidad
                            )
                    );

            long valorSkins =
                skins.Sum(
                    x =>
                        (long)x.PrecioOro
                );

            int finalizadas =
                partidas.Count(
                    x =>
                        string.Equals(
                            x.EstadoPartida,
                            "Finalizada",
                            StringComparison.OrdinalIgnoreCase
                        )
                );

            int enCurso =
                partidas.Count(
                    x =>
                        string.Equals(
                            x.EstadoPartida,
                            "EnCurso",
                            StringComparison.OrdinalIgnoreCase
                        )
                        ||
                        string.Equals(
                            x.EstadoPartida,
                            "Jugando",
                            StringComparison.OrdinalIgnoreCase
                        )
                );

            int pendientes =
                reportes.Count(
                    x =>
                        string.Equals(
                            x.Estado,
                            "Pendiente",
                            StringComparison.OrdinalIgnoreCase
                        )
                );

            return Ok(
                new AdminReporteMensualDTO
                {
                    NombreJuego =
                        "PAC-MAN CR",

                    NombreSistema =
                        "Centro de Administración",

                    CorreoAdministrador =
                        CorreoAdministrador,

                    Anio =
                        anio,

                    Mes =
                        mes,

                    NombrePeriodo =
                        ObtenerNombrePeriodo(
                            anio,
                            mes
                        ),

                    FechaGeneracionUtc =
                        DateTime.UtcNow,

                    TotalUsuariosNuevos =
                        usuariosNuevos.Count,

                    TotalAccesos =
                        accesos.Count,

                    TotalPartidas =
                        partidas.Count,

                    PartidasFinalizadas =
                        finalizadas,

                    PartidasEnCurso =
                        enCurso,

                    TotalMovimientosOro =
                        transacciones.Count,

                    OroGanado =
                        oroGanado,

                    OroGastado =
                        oroGastado,

                    TotalSkinsObtenidas =
                        skins.Count,

                    ValorSkinsEnOro =
                        valorSkins,

                    TotalReportes =
                        reportes.Count,

                    ReportesPendientes =
                        pendientes,

                    UsuariosNuevos =
                        usuariosNuevos,

                    Accesos =
                        accesos,

                    Partidas =
                        partidas,

                    Transacciones =
                        transacciones,

                    Skins =
                        skins,

                    Resultados =
                        resultados,

                    Reportes =
                        reportes,

                    TopJugadores =
                        topJugadores
                }
            );
        }


        // =========================================================
        // GET:
        // api/Admin/ReportesSistema/Economia?anio=2026&mes=8
        // =========================================================

        [HttpGet("ReportesSistema/Economia")]
        public async Task<ActionResult<AdminReporteEconomiaDTO>>
            ObtenerReporteEconomia(
                [FromQuery] int anio,
                [FromQuery] int mes
            )
        {
            if (
                !await TienePermisoAdmin()
            )
            {
                return Unauthorized(
                    "Sesión administrativa no válida."
                );
            }

            if (
                !PeriodoValido(
                    anio,
                    mes
                )
            )
            {
                return BadRequest(
                    "El año o mes indicado no es válido."
                );
            }

            DateTime inicio =
                new DateTime(
                    anio,
                    mes,
                    1
                );

            DateTime fin =
                inicio.AddMonths(1);

            var movimientos =
                await (
                    from transaccion
                    in _context.TransaccionesOros.AsNoTracking()

                    join usuario
                    in _context.Usuarios.AsNoTracking()

                    on transaccion.UsuarioId
                    equals usuario.UsuarioId

                    where
                        usuario.Correo.ToLower() !=
                            CorreoAdministrador
                        &&
                        transaccion.FechaMovimiento >=
                            inicio
                        &&
                        transaccion.FechaMovimiento <
                            fin

                    orderby
                        transaccion.FechaMovimiento descending

                    select
                        new AdminTransaccionDTO
                        {
                            TransaccionId =
                                transaccion.TransaccionId,

                            UsuarioId =
                                transaccion.UsuarioId,

                            NombreUsuario =
                                usuario.NombreUsuario,

                            Cantidad =
                                transaccion.Cantidad,

                            TipoMovimiento =
                                transaccion.TipoMovimiento,

                            Descripcion =
                                transaccion.Descripcion,

                            FechaMovimiento =
                                transaccion.FechaMovimiento
                        }
                )
                .ToListAsync();

            var skins =
                await (
                    from usuarioSkin
                    in _context.UsuarioSkins.AsNoTracking()

                    join usuario
                    in _context.Usuarios.AsNoTracking()

                    on usuarioSkin.UsuarioId
                    equals usuario.UsuarioId

                    join skin
                    in _context.Skins.AsNoTracking()

                    on usuarioSkin.SkinId
                    equals skin.SkinId

                    where
                        usuario.Correo.ToLower() !=
                            CorreoAdministrador
                        &&
                        usuarioSkin.FechaObtencion >=
                            inicio
                        &&
                        usuarioSkin.FechaObtencion <
                            fin

                    orderby
                        usuarioSkin.FechaObtencion descending

                    select
                        new AdminCompraSkinDTO
                        {
                            UsuarioSkinId =
                                usuarioSkin.UsuarioSkinId,

                            UsuarioId =
                                usuario.UsuarioId,

                            NombreUsuario =
                                usuario.NombreUsuario,

                            SkinId =
                                skin.SkinId,

                            NombreSkin =
                                skin.NombreSkin,

                            TipoPersonaje =
                                skin.TipoPersonaje,

                            PrecioOro =
                                skin.PrecioOro,

                            Equipada =
                                usuarioSkin.Equipada,

                            FechaObtencion =
                                usuarioSkin.FechaObtencion
                        }
                )
                .ToListAsync();

            long oroEntrante =
                movimientos
                    .Where(
                        x =>
                            !EsMovimientoGasto(
                                x.TipoMovimiento,
                                x.Cantidad
                            )
                    )
                    .Sum(
                        x =>
                            Math.Abs(
                                (long)x.Cantidad
                            )
                    );

            long oroGastado =
                movimientos
                    .Where(
                        x =>
                            EsMovimientoGasto(
                                x.TipoMovimiento,
                                x.Cantidad
                            )
                    )
                    .Sum(
                        x =>
                            Math.Abs(
                                (long)x.Cantidad
                            )
                    );

            return Ok(
                new AdminReporteEconomiaDTO
                {
                    NombreJuego =
                        "PAC-MAN CR",

                    NombrePeriodo =
                        ObtenerNombrePeriodo(
                            anio,
                            mes
                        ),

                    FechaGeneracionUtc =
                        DateTime.UtcNow,

                    TotalMovimientos =
                        movimientos.Count,

                    OroEntrante =
                        oroEntrante,

                    OroGastado =
                        oroGastado,

                    BalanceNeto =
                        oroEntrante -
                        oroGastado,

                    SkinsObtenidas =
                        skins.Count,

                    ValorSkinsEnOro =
                        skins.Sum(
                            x =>
                                (long)x.PrecioOro
                        ),

                    Movimientos =
                        movimientos,

                    Skins =
                        skins
                }
            );
        }


        // =========================================================
        // GET:
        // api/Admin/ReportesSistema/Partidas?anio=2026&mes=8
        // =========================================================

        [HttpGet("ReportesSistema/Partidas")]
        public async Task<ActionResult<AdminReportePartidasDTO>>
            ObtenerReportePartidas(
                [FromQuery] int anio,
                [FromQuery] int mes
            )
        {
            if (
                !await TienePermisoAdmin()
            )
            {
                return Unauthorized(
                    "Sesión administrativa no válida."
                );
            }

            if (
                !PeriodoValido(
                    anio,
                    mes
                )
            )
            {
                return BadRequest(
                    "El año o mes indicado no es válido."
                );
            }

            DateTime inicio =
                new DateTime(
                    anio,
                    mes,
                    1
                );

            DateTime fin =
                inicio.AddMonths(1);

            var partidas =
                await _context.Partidas
                    .AsNoTracking()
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
                            x.Sala
                    )
                    .Where(
                        x =>
                            x.FechaInicio.HasValue
                            &&
                            x.FechaInicio.Value >=
                                inicio
                            &&
                            x.FechaInicio.Value <
                                fin
                    )
                    .OrderByDescending(
                        x =>
                            x.FechaInicio
                    )
                    .Select(
                        x =>
                            new AdminPartidaDTO
                            {
                                PartidaId =
                                    x.PartidaId,

                                SalaId =
                                    x.SalaId,

                                CodigoSala =
                                    x.Sala.CodigoSala,

                                MapaId =
                                    x.MapaId,

                                NombreMapa =
                                    x.Mapa.NombreMapa,

                                DificultadId =
                                    x.DificultadId,

                                NombreDificultad =
                                    x.Dificultad.NombreDificultad,

                                EstadoPartida =
                                    x.EstadoPartida,

                                FechaInicio =
                                    x.FechaInicio,

                                FechaFin =
                                    x.FechaFin,

                                GanadorId =
                                    x.GanadorId
                            }
                    )
                    .ToListAsync();

            var resultados =
                await (
                    from resultado
                    in _context.ResultadoPartida.AsNoTracking()

                    join usuario
                    in _context.Usuarios.AsNoTracking()

                    on resultado.UsuarioId
                    equals usuario.UsuarioId

                    where
                        usuario.Correo.ToLower() !=
                            CorreoAdministrador
                        &&
                        resultado.FechaRegistro >=
                            inicio
                        &&
                        resultado.FechaRegistro <
                            fin

                    select
                        new AdminResultadoReporteDTO
                        {
                            ResultadoId =
                                resultado.ResultadoId,

                            PartidaId =
                                resultado.PartidaId,

                            UsuarioId =
                                resultado.UsuarioId,

                            NombreUsuario =
                                usuario.NombreUsuario,

                            RolId =
                                resultado.RolId,

                            PosicionFinal =
                                resultado.PosicionFinal,

                            PuntosObtenidos =
                                resultado.PuntosObtenidos,

                            OroGanado =
                                resultado.OroGanado,

                            FechaRegistro =
                                resultado.FechaRegistro
                        }
                )
                .ToListAsync();

            var top =
                resultados
                    .GroupBy(
                        x =>
                            new
                            {
                                x.UsuarioId,
                                x.NombreUsuario
                            }
                    )
                    .Select(
                        g =>
                            new AdminTopJugadorPeriodoDTO
                            {
                                UsuarioId =
                                    g.Key.UsuarioId,

                                NombreUsuario =
                                    g.Key.NombreUsuario,

                                PartidasJugadas =
                                    g.Select(
                                        x =>
                                            x.PartidaId
                                    )
                                    .Distinct()
                                    .Count(),

                                PuntosObtenidos =
                                    g.Sum(
                                        x =>
                                            x.PuntosObtenidos
                                    ),

                                OroGanado =
                                    g.Sum(
                                        x =>
                                            x.OroGanado
                                    )
                            }
                    )
                    .OrderByDescending(
                        x =>
                            x.PuntosObtenidos
                    )
                    .Take(10)
                    .ToList();

            return Ok(
                new AdminReportePartidasDTO
                {
                    NombreJuego =
                        "PAC-MAN CR",

                    NombrePeriodo =
                        ObtenerNombrePeriodo(
                            anio,
                            mes
                        ),

                    FechaGeneracionUtc =
                        DateTime.UtcNow,

                    TotalPartidas =
                        partidas.Count,

                    PartidasFinalizadas =
                        partidas.Count(
                            x =>
                                string.Equals(
                                    x.EstadoPartida,
                                    "Finalizada",
                                    StringComparison.OrdinalIgnoreCase
                                )
                        ),

                    PartidasEnCurso =
                        partidas.Count(
                            x =>
                                string.Equals(
                                    x.EstadoPartida,
                                    "EnCurso",
                                    StringComparison.OrdinalIgnoreCase
                                )
                                ||
                                string.Equals(
                                    x.EstadoPartida,
                                    "Jugando",
                                    StringComparison.OrdinalIgnoreCase
                                )
                        ),

                    TotalResultados =
                        resultados.Count,

                    PuntosGenerados =
                        resultados.Sum(
                            x =>
                                (long)x.PuntosObtenidos
                        ),

                    OroEntregado =
                        resultados.Sum(
                            x =>
                                (long)x.OroGanado
                        ),

                    Partidas =
                        partidas,

                    TopJugadores =
                        top
                }
            );
        }


        // =========================================================
        // GET:
        // api/Admin/ReportesSistema/Usuarios?anio=2026&mes=8
        // =========================================================

        [HttpGet("ReportesSistema/Usuarios")]
        public async Task<ActionResult<AdminReporteUsuariosDTO>>
            ObtenerReporteUsuarios(
                [FromQuery] int anio,
                [FromQuery] int mes
            )
        {
            if (
                !await TienePermisoAdmin()
            )
            {
                return Unauthorized(
                    "Sesión administrativa no válida."
                );
            }

            if (
                !PeriodoValido(
                    anio,
                    mes
                )
            )
            {
                return BadRequest(
                    "El año o mes indicado no es válido."
                );
            }

            DateTime inicio =
                new DateTime(
                    anio,
                    mes,
                    1
                );

            DateTime fin =
                inicio.AddMonths(1);

            var usuarios =
                await _context.Usuarios
                    .AsNoTracking()
                    .Where(
                        x =>
                            x.Correo.ToLower() !=
                                CorreoAdministrador
                            &&
                            x.FechaRegistro >=
                                inicio
                            &&
                            x.FechaRegistro <
                                fin
                    )
                    .OrderBy(
                        x =>
                            x.FechaRegistro
                    )
                    .Select(
                        x =>
                            new AdminUsuarioDTO
                            {
                                UsuarioId =
                                    x.UsuarioId,

                                NombreUsuario =
                                    x.NombreUsuario,

                                Correo =
                                    x.Correo,

                                FotoPerfil =
                                    x.FotoPerfil,

                                Nivel =
                                    x.Nivel,

                                OroActual =
                                    x.OroActual,

                                EstadoCuenta =
                                    x.EstadoCuenta,

                                FechaRegistro =
                                    x.FechaRegistro,

                                UltimoAcceso =
                                    x.UltimoAcceso
                            }
                    )
                    .ToListAsync();

            var accesos =
                await (
                    from acceso
                    in _context.HistorialAccesos.AsNoTracking()

                    join usuario
                    in _context.Usuarios.AsNoTracking()

                    on acceso.UsuarioId
                    equals usuario.UsuarioId

                    where
                        usuario.Correo.ToLower() !=
                            CorreoAdministrador
                        &&
                        acceso.FechaIngreso >=
                            inicio
                        &&
                        acceso.FechaIngreso <
                            fin

                    orderby
                        acceso.FechaIngreso descending

                    select
                        new AdminAccesoDTO
                        {
                            AccesoId =
                                acceso.AccesoId,

                            UsuarioId =
                                acceso.UsuarioId,

                            NombreUsuario =
                                usuario.NombreUsuario,

                            FechaIngreso =
                                acceso.FechaIngreso,

                            DireccionIp =
                                acceso.DireccionIp,

                            Dispositivo =
                                acceso.Dispositivo,

                            SistemaOperativo =
                                acceso.SistemaOperativo
                        }
                )
                .ToListAsync();

            int activos =
                await _context.Usuarios
                    .AsNoTracking()
                    .CountAsync(
                        x =>
                            x.Correo.ToLower() !=
                                CorreoAdministrador
                            &&
                            x.EstadoCuenta.ToLower() ==
                                "activo"
                    );

            int bloqueados =
                await _context.Usuarios
                    .AsNoTracking()
                    .CountAsync(
                        x =>
                            x.Correo.ToLower() !=
                                CorreoAdministrador
                            &&
                            x.EstadoCuenta.ToLower() ==
                                "bloqueado"
                    );

            return Ok(
                new AdminReporteUsuariosDTO
                {
                    NombreJuego =
                        "PAC-MAN CR",

                    NombrePeriodo =
                        ObtenerNombrePeriodo(
                            anio,
                            mes
                        ),

                    FechaGeneracionUtc =
                        DateTime.UtcNow,

                    TotalUsuariosNuevos =
                        usuarios.Count,

                    TotalAccesos =
                        accesos.Count,

                    UsuariosActivosActuales =
                        activos,

                    UsuariosBloqueadosActuales =
                        bloqueados,

                    UsuariosNuevos =
                        usuarios,

                    Accesos =
                        accesos
                }
            );
        }


        // =========================================================
        // POST: api/Admin/CambiarContrasena
        // =========================================================

        [HttpPost("CambiarContrasena")]
        public async Task<IActionResult> CambiarContrasena(
            [FromBody] AdminCambiarContrasenaDTO request
        )
        {
            var sesion =
                await ObtenerSesionAdminValida();

            if (sesion == null)
            {
                return Unauthorized(
                    "Sesión administrativa no válida."
                );
            }

            if (request == null)
            {
                return BadRequest(
                    "Debe enviar los datos de contraseña."
                );
            }

            string actual =
                request.ContrasenaActual
                ?? string.Empty;

            string nueva =
                request.NuevaContrasena
                ?? string.Empty;

            string confirmar =
                request.ConfirmarContrasena
                ?? string.Empty;

            if (
                string.IsNullOrWhiteSpace(actual)
                ||
                string.IsNullOrWhiteSpace(nueva)
                ||
                string.IsNullOrWhiteSpace(confirmar)
            )
            {
                return BadRequest(
                    "Debe completar todos los campos."
                );
            }

            string? error =
                ValidarContrasenaSegura(
                    nueva
                );

            if (error != null)
            {
                return BadRequest(
                    error
                );
            }

            if (
                nueva !=
                confirmar
            )
            {
                return BadRequest(
                    "Las nuevas contraseñas no coinciden."
                );
            }

            var usuario =
                await _context.Usuarios
                    .FirstOrDefaultAsync(
                        x =>
                            x.UsuarioId ==
                            sesion.UsuarioId
                    );

            if (
                usuario == null
                ||
                !EsCorreoAdministrador(
                    usuario.Correo
                )
            )
            {
                return Unauthorized(
                    "Cuenta administrativa no válida."
                );
            }

            string hashActual =
                SeguridadHelper
                    .GenerarHashSHA256(
                        actual
                    );

            if (
                !HashesCoinciden(
                    usuario.ContrasenaHash,
                    hashActual
                )
            )
            {
                return Unauthorized(
                    "La contraseña actual es incorrecta."
                );
            }

            string hashNuevo =
                SeguridadHelper
                    .GenerarHashSHA256(
                        nueva
                    );

            if (
                HashesCoinciden(
                    usuario.ContrasenaHash,
                    hashNuevo
                )
            )
            {
                return BadRequest(
                    "La nueva contraseña debe ser diferente de la actual."
                );
            }

            usuario.ContrasenaHash =
                hashNuevo;

            await _context.SaveChangesAsync();

            // Invalida las sesiones administrativas.
            foreach (
                string token
                in SesionesAdmin.Keys
            )
            {
                SesionesAdmin.TryRemove(
                    token,
                    out _
                );
            }

            return Ok(
                new
                {
                    mensaje =
                        "Contraseña administrativa actualizada. " +
                        "Debe iniciar sesión nuevamente."
                }
            );
        }


        // =========================================================
        // SEGURIDAD ADMINISTRATIVA
        // =========================================================

        private async Task<bool> TienePermisoAdmin()
        {
            return
                await ObtenerSesionAdminValida()
                != null;
        }


        private async Task<SesionAdminInterna?>
            ObtenerSesionAdminValida()
        {
            LimpiarSesionesVencidas();

            string? token =
                ObtenerTokenHeader();

            if (
                string.IsNullOrWhiteSpace(
                    token
                )
            )
            {
                return null;
            }

            if (
                !SesionesAdmin.TryGetValue(
                    token,
                    out var sesion
                )
            )
            {
                return null;
            }

            if (
                sesion.VenceUtc <=
                DateTime.UtcNow
            )
            {
                SesionesAdmin.TryRemove(
                    token,
                    out _
                );

                return null;
            }

            var usuario =
                await _context.Usuarios
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        x =>
                            x.UsuarioId ==
                            sesion.UsuarioId
                    );

            if (
                usuario == null
                ||
                !EsCorreoAdministrador(
                    usuario.Correo
                )
                ||
                !EsCuentaActiva(
                    usuario.EstadoCuenta
                )
            )
            {
                SesionesAdmin.TryRemove(
                    token,
                    out _
                );

                return null;
            }

            return sesion;
        }


        private string? ObtenerTokenHeader()
        {
            if (
                !Request.Headers.TryGetValue(
                    "X-Admin-Token",
                    out var valores
                )
            )
            {
                return null;
            }

            return valores
                .FirstOrDefault()
                ?.Trim();
        }


        private static string CrearTokenSeguro()
        {
            byte[] bytes =
                RandomNumberGenerator
                    .GetBytes(48);

            return Convert
                .ToHexString(
                    bytes
                );
        }


        private static void LimpiarSesionesVencidas()
        {
            DateTime ahora =
                DateTime.UtcNow;

            foreach (
                var elemento
                in SesionesAdmin.ToArray()
            )
            {
                if (
                    elemento.Value.VenceUtc <=
                    ahora
                )
                {
                    SesionesAdmin.TryRemove(
                        elemento.Key,
                        out _
                    );
                }
            }
        }


        // =========================================================
        // CONTRASEÑA SEGURA
        // =========================================================

        private static string? ValidarContrasenaSegura(
            string contrasena
        )
        {
            if (
                string.IsNullOrWhiteSpace(
                    contrasena
                )
            )
            {
                return
                    "La contraseña es obligatoria.";
            }

            if (
                contrasena.Length < 12
            )
            {
                return
                    "La contraseña administrativa debe tener al menos 12 caracteres.";
            }

            if (
                contrasena.Length > 100
            )
            {
                return
                    "La contraseña no puede superar los 100 caracteres.";
            }

            if (
                !contrasena.Any(
                    char.IsUpper
                )
            )
            {
                return
                    "Debe contener al menos una letra mayúscula.";
            }

            if (
                !contrasena.Any(
                    char.IsLower
                )
            )
            {
                return
                    "Debe contener al menos una letra minúscula.";
            }

            if (
                !contrasena.Any(
                    char.IsDigit
                )
            )
            {
                return
                    "Debe contener al menos un número.";
            }

            if (
                !contrasena.Any(
                    x =>
                        !char.IsLetterOrDigit(x)
                )
            )
            {
                return
                    "Debe contener al menos un símbolo.";
            }

            return null;
        }


        // =========================================================
        // REPORTES - UTILIDADES
        // =========================================================

        private static bool PeriodoValido(
            int anio,
            int mes
        )
        {
            return
                anio >= 2020
                &&
                anio <= 2100
                &&
                mes >= 1
                &&
                mes <= 12;
        }


        private static string ObtenerNombrePeriodo(
            int anio,
            int mes
        )
        {
            string[] meses =
            {
                "",
                "Enero",
                "Febrero",
                "Marzo",
                "Abril",
                "Mayo",
                "Junio",
                "Julio",
                "Agosto",
                "Septiembre",
                "Octubre",
                "Noviembre",
                "Diciembre"
            };

            if (
                !PeriodoValido(
                    anio,
                    mes
                )
            )
            {
                return
                    $"{mes:00}/{anio}";
            }

            return
                $"{meses[mes]} {anio}";
        }


        // =========================================================
        // UTILIDADES GENERALES
        // =========================================================

        private static string NormalizarCorreo(
            string? correo
        )
        {
            return (
                correo
                ?? string.Empty
            )
            .Trim()
            .ToLowerInvariant();
        }


        private static bool EsCorreoAdministrador(
            string? correo
        )
        {
            return string.Equals(
                NormalizarCorreo(
                    correo
                ),
                CorreoAdministrador,
                StringComparison.OrdinalIgnoreCase
            );
        }


        private static bool HashesCoinciden(
            string primerHash,
            string segundoHash
        )
        {
            return string.Equals(
                primerHash,
                segundoHash,
                StringComparison.OrdinalIgnoreCase
            );
        }


        private static bool EsCuentaActiva(
            string? estado
        )
        {
            string valor =
                (
                    estado
                    ?? string.Empty
                )
                .Trim()
                .ToLowerInvariant();

            return
                valor == "activo"
                ||
                valor == "activa"
                ||
                valor == "active";
        }


        private static string NormalizarEstado(
            string estado
        )
        {
            string valor =
                estado
                    .Trim()
                    .ToLowerInvariant();

            return valor switch
            {
                "activo" =>
                    "Activo",

                "activa" =>
                    "Activo",

                "inactivo" =>
                    "Inactivo",

                "inactiva" =>
                    "Inactivo",

                "bloqueado" =>
                    "Bloqueado",

                "bloqueada" =>
                    "Bloqueado",

                _ =>
                    estado.Trim()
            };
        }


        private static bool EsMovimientoGasto(
            string? tipoMovimiento,
            int cantidad
        )
        {
            if (
                cantidad < 0
            )
            {
                return true;
            }

            string tipo =
                (
                    tipoMovimiento
                    ?? string.Empty
                )
                .Trim()
                .ToLowerInvariant();

            return
                tipo.Contains("compra")
                ||
                tipo.Contains("gasto")
                ||
                tipo.Contains("skin");
        }


        // =========================================================
        // SESIÓN INTERNA
        // =========================================================

        private sealed class SesionAdminInterna
        {
            public int UsuarioId { get; set; }

            public string Correo { get; set; } =
                string.Empty;

            public DateTime CreadaUtc { get; set; }

            public DateTime VenceUtc { get; set; }
        }
    }


    // =============================================================
    // DTO - LOGIN
    // =============================================================

    public class AdminLoginDTO
    {
        public string Correo { get; set; } =
            string.Empty;

        public string Contrasena { get; set; } =
            string.Empty;
    }


    // =============================================================
    // DTO - SESIÓN
    // =============================================================

    public class AdminSesionRespuestaDTO
    {
        public string Token { get; set; } =
            string.Empty;

        public int UsuarioId { get; set; }

        public string NombreUsuario { get; set; } =
            string.Empty;

        public string Correo { get; set; } =
            string.Empty;

        public DateTime VenceUtc { get; set; }
    }


    // =============================================================
    // DTO - RESUMEN
    // =============================================================

    public class AdminResumenDTO
    {
        public int TotalUsuarios { get; set; }

        public int UsuariosActivos { get; set; }

        public int NuevosUsuariosHoy { get; set; }

        public int AccesosUltimas24Horas { get; set; }

        public int TotalPartidas { get; set; }

        public int PartidasFinalizadas { get; set; }

        public int PartidasEnCurso { get; set; }

        public int ReportesPendientes { get; set; }

        public int TotalSkinsCompradas { get; set; }

        public long OroActualJugadores { get; set; }

        public long OroGanadoHistorico { get; set; }

        public long OroGastadoHistorico { get; set; }
    }


    // =============================================================
    // DTO - USUARIO
    // =============================================================

    public class AdminUsuarioDTO
    {
        public int UsuarioId { get; set; }

        public string NombreUsuario { get; set; } =
            string.Empty;

        public string Correo { get; set; } =
            string.Empty;

        public string? FotoPerfil { get; set; }

        public int Nivel { get; set; }

        public int OroActual { get; set; }

        public string EstadoCuenta { get; set; } =
            string.Empty;

        public DateTime FechaRegistro { get; set; }

        public DateTime? UltimoAcceso { get; set; }
    }


    // =============================================================
    // DTO - DETALLE USUARIO
    // =============================================================

    public class AdminUsuarioDetalleDTO :
        AdminUsuarioDTO
    {
        public int PartidasJugadas { get; set; }

        public int PartidasGanadas { get; set; }

        public int PartidasPerdidas { get; set; }

        public int FrutasConsumidas { get; set; }

        public int OroGanadoHistorico { get; set; }

        public long OroGastadoHistorico { get; set; }

        public int PuntosRanking { get; set; }

        public int? PosicionRanking { get; set; }

        public List<AdminAccesoDTO> Accesos { get; set; } =
            new();

        public List<AdminTransaccionDTO> Transacciones { get; set; } =
            new();

        public List<AdminResultadoDTO> Resultados { get; set; } =
            new();

        public List<AdminUsuarioSkinDTO> Skins { get; set; } =
            new();
    }


    // =============================================================
    // DTO - CAMBIAR ESTADO USUARIO
    // =============================================================

    public class AdminCambiarEstadoUsuarioDTO
    {
        public string Estado { get; set; } =
            string.Empty;
    }


    // =============================================================
    // DTO - ACCESO
    // =============================================================

    public class AdminAccesoDTO
    {
        public int AccesoId { get; set; }

        public int UsuarioId { get; set; }

        public string NombreUsuario { get; set; } =
            string.Empty;

        public DateTime FechaIngreso { get; set; }

        public string DireccionIp { get; set; } =
            string.Empty;

        public string Dispositivo { get; set; } =
            string.Empty;

        public string SistemaOperativo { get; set; } =
            string.Empty;
    }


    // =============================================================
    // DTO - PARTIDA
    // =============================================================

    public class AdminPartidaDTO
    {
        public int PartidaId { get; set; }

        public int SalaId { get; set; }

        public string CodigoSala { get; set; } =
            string.Empty;

        public int MapaId { get; set; }

        public string NombreMapa { get; set; } =
            string.Empty;

        public int DificultadId { get; set; }

        public string NombreDificultad { get; set; } =
            string.Empty;

        public string EstadoPartida { get; set; } =
            string.Empty;

        public DateTime? FechaInicio { get; set; }

        public DateTime? FechaFin { get; set; }

        public int? GanadorId { get; set; }
    }


    // =============================================================
    // DTO - TRANSACCIÓN
    // =============================================================

    public class AdminTransaccionDTO
    {
        public int TransaccionId { get; set; }

        public int UsuarioId { get; set; }

        public string NombreUsuario { get; set; } =
            string.Empty;

        public int Cantidad { get; set; }

        public string TipoMovimiento { get; set; } =
            string.Empty;

        public string? Descripcion { get; set; }

        public DateTime FechaMovimiento { get; set; }
    }


    // =============================================================
    // DTO - RANKING
    // =============================================================

    public class AdminRankingDTO
    {
        public int RankingId { get; set; }

        public int UsuarioId { get; set; }

        public string NombreUsuario { get; set; } =
            string.Empty;

        public int Puntos { get; set; }

        public int? PosicionActual { get; set; }

        public DateTime FechaActualizacion { get; set; }
    }


    // =============================================================
    // DTO - REPORTE DE JUGADOR
    // =============================================================

    public class AdminReporteDTO
    {
        public int ReporteId { get; set; }

        public int UsuarioReportaId { get; set; }

        public string UsuarioReporta { get; set; } =
            string.Empty;

        public int UsuarioReportadoId { get; set; }

        public string UsuarioReportado { get; set; } =
            string.Empty;

        public string Motivo { get; set; } =
            string.Empty;

        public string Estado { get; set; } =
            string.Empty;

        public DateTime FechaReporte { get; set; }
    }


    public class AdminCambiarEstadoReporteDTO
    {
        public string Estado { get; set; } =
            string.Empty;
    }


    // =============================================================
    // DTO - RESULTADO
    // =============================================================

    public class AdminResultadoDTO
    {
        public int ResultadoId { get; set; }

        public int PartidaId { get; set; }

        public int UsuarioId { get; set; }

        public int RolId { get; set; }

        public int PosicionFinal { get; set; }

        public int PuntosObtenidos { get; set; }

        public int OroGanado { get; set; }

        public DateTime FechaRegistro { get; set; }
    }


    // =============================================================
    // DTO - RESULTADO PARA REPORTE
    // =============================================================

    public class AdminResultadoReporteDTO
    {
        public int ResultadoId { get; set; }

        public int PartidaId { get; set; }

        public int UsuarioId { get; set; }

        public string NombreUsuario { get; set; } =
            string.Empty;

        public int RolId { get; set; }

        public int PosicionFinal { get; set; }

        public int PuntosObtenidos { get; set; }

        public int OroGanado { get; set; }

        public DateTime FechaRegistro { get; set; }
    }


    // =============================================================
    // DTO - SKIN DE USUARIO
    // =============================================================

    public class AdminUsuarioSkinDTO
    {
        public int UsuarioSkinId { get; set; }

        public int SkinId { get; set; }

        public string NombreSkin { get; set; } =
            string.Empty;

        public string TipoPersonaje { get; set; } =
            string.Empty;

        public int PrecioOro { get; set; }

        public bool Equipada { get; set; }

        public DateTime FechaObtencion { get; set; }
    }


    // =============================================================
    // DTO - COMPRA / OBTENCIÓN SKIN
    // =============================================================

    public class AdminCompraSkinDTO
    {
        public int UsuarioSkinId { get; set; }

        public int UsuarioId { get; set; }

        public string NombreUsuario { get; set; } =
            string.Empty;

        public int SkinId { get; set; }

        public string NombreSkin { get; set; } =
            string.Empty;

        public string TipoPersonaje { get; set; } =
            string.Empty;

        public int PrecioOro { get; set; }

        public bool Equipada { get; set; }

        public DateTime FechaObtencion { get; set; }
    }


    // =============================================================
    // DTO - TOP JUGADOR POR PERÍODO
    // =============================================================

    public class AdminTopJugadorPeriodoDTO
    {
        public int UsuarioId { get; set; }

        public string NombreUsuario { get; set; } =
            string.Empty;

        public int PartidasJugadas { get; set; }

        public int PuntosObtenidos { get; set; }

        public int OroGanado { get; set; }
    }


    // =============================================================
    // DTO - REPORTE MENSUAL COMPLETO
    // =============================================================

    public class AdminReporteMensualDTO
    {
        public string NombreJuego { get; set; } =
            string.Empty;

        public string NombreSistema { get; set; } =
            string.Empty;

        public string CorreoAdministrador { get; set; } =
            string.Empty;

        public int Anio { get; set; }

        public int Mes { get; set; }

        public string NombrePeriodo { get; set; } =
            string.Empty;

        public DateTime FechaGeneracionUtc { get; set; }

        public int TotalUsuariosNuevos { get; set; }

        public int TotalAccesos { get; set; }

        public int TotalPartidas { get; set; }

        public int PartidasFinalizadas { get; set; }

        public int PartidasEnCurso { get; set; }

        public int TotalMovimientosOro { get; set; }

        public long OroGanado { get; set; }

        public long OroGastado { get; set; }

        public int TotalSkinsObtenidas { get; set; }

        public long ValorSkinsEnOro { get; set; }

        public int TotalReportes { get; set; }

        public int ReportesPendientes { get; set; }

        public List<AdminUsuarioDTO> UsuariosNuevos { get; set; } =
            new();

        public List<AdminAccesoDTO> Accesos { get; set; } =
            new();

        public List<AdminPartidaDTO> Partidas { get; set; } =
            new();

        public List<AdminTransaccionDTO> Transacciones { get; set; } =
            new();

        public List<AdminCompraSkinDTO> Skins { get; set; } =
            new();

        public List<AdminResultadoReporteDTO> Resultados { get; set; } =
            new();

        public List<AdminReporteDTO> Reportes { get; set; } =
            new();

        public List<AdminTopJugadorPeriodoDTO> TopJugadores { get; set; } =
            new();
    }


    // =============================================================
    // DTO - REPORTE ECONÓMICO
    // =============================================================

    public class AdminReporteEconomiaDTO
    {
        public string NombreJuego { get; set; } =
            string.Empty;

        public string NombrePeriodo { get; set; } =
            string.Empty;

        public DateTime FechaGeneracionUtc { get; set; }

        public int TotalMovimientos { get; set; }

        public long OroEntrante { get; set; }

        public long OroGastado { get; set; }

        public long BalanceNeto { get; set; }

        public int SkinsObtenidas { get; set; }

        public long ValorSkinsEnOro { get; set; }

        public List<AdminTransaccionDTO> Movimientos { get; set; } =
            new();

        public List<AdminCompraSkinDTO> Skins { get; set; } =
            new();
    }


    // =============================================================
    // DTO - REPORTE DE PARTIDAS
    // =============================================================

    public class AdminReportePartidasDTO
    {
        public string NombreJuego { get; set; } =
            string.Empty;

        public string NombrePeriodo { get; set; } =
            string.Empty;

        public DateTime FechaGeneracionUtc { get; set; }

        public int TotalPartidas { get; set; }

        public int PartidasFinalizadas { get; set; }

        public int PartidasEnCurso { get; set; }

        public int TotalResultados { get; set; }

        public long PuntosGenerados { get; set; }

        public long OroEntregado { get; set; }

        public List<AdminPartidaDTO> Partidas { get; set; } =
            new();

        public List<AdminTopJugadorPeriodoDTO> TopJugadores { get; set; } =
            new();
    }


    // =============================================================
    // DTO - REPORTE DE USUARIOS
    // =============================================================

    public class AdminReporteUsuariosDTO
    {
        public string NombreJuego { get; set; } =
            string.Empty;

        public string NombrePeriodo { get; set; } =
            string.Empty;

        public DateTime FechaGeneracionUtc { get; set; }

        public int TotalUsuariosNuevos { get; set; }

        public int TotalAccesos { get; set; }

        public int UsuariosActivosActuales { get; set; }

        public int UsuariosBloqueadosActuales { get; set; }

        public List<AdminUsuarioDTO> UsuariosNuevos { get; set; } =
            new();

        public List<AdminAccesoDTO> Accesos { get; set; } =
            new();
    }


    // =============================================================
    // DTO - CAMBIO DE CONTRASEÑA ADMIN
    // =============================================================

    public class AdminCambiarContrasenaDTO
    {
        public string ContrasenaActual { get; set; } =
            string.Empty;

        public string NuevaContrasena { get; set; } =
            string.Empty;

        public string ConfirmarContrasena { get; set; } =
            string.Empty;
    }
}