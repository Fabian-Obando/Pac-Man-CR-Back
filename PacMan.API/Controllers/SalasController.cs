using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalasController : ControllerBase
    {
        private readonly VentasContext _context;

        /*
         * Tiempo máximo de seguridad para una sala que
         * quedó abandonada por cierre del navegador,
         * caída de la app, etc.
         *
         * El cierre normal del creador se manejará mediante
         * el endpoint /abandonar.
         */
        private static readonly TimeSpan TiempoMaximoSala =
            TimeSpan.FromHours(6);


        public SalasController(
            VentasContext context
        )
        {
            _context = context;
        }


        /* =====================================================
           OBTENER SALAS ACTIVAS
        ===================================================== */

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SalaRespuestaDTO>>>
            ObtenerSalas()
        {
            /*
             * Primero limpiamos salas extremadamente antiguas.
             *
             * Esto sirve como respaldo si:
             * - se cerró la aplicación;
             * - se perdió Internet;
             * - Android mató el proceso;
             * - el navegador se cerró inesperadamente.
             */
            await CerrarSalasAntiguas();


            var salas = await _context.Salas

                .AsNoTracking()

                .Include(x =>
                    x.JugadorCreador
                )

                .Where(x =>
                    x.EstadoSala != "Cerrada" &&
                    x.EstadoSala != "Finalizada"
                )

                .OrderByDescending(x =>
                    x.FechaCreacion
                )

                .Select(sala =>
                    new SalaRespuestaDTO
                    {
                        SalaId =
                            sala.SalaId,

                        CodigoSala =
                            sala.CodigoSala,

                        JugadorCreadorId =
                            sala.JugadorCreadorId,

                        NombreCreador =
                            sala.JugadorCreador.NombreUsuario,

                        EstadoSala =
                            sala.EstadoSala,

                        JugadoresActuales =
                            sala.JugadoresActuales,

                        MaxJugadores =
                            sala.MaxJugadores,

                        FechaCreacion =
                            sala.FechaCreacion
                    }
                )

                .ToListAsync();


            return Ok(salas);
        }


        /* =====================================================
           OBTENER UNA SALA
        ===================================================== */

        [HttpGet("{id:int}")]
        public async Task<ActionResult<SalaRespuestaDTO>>
            ObtenerSala(int id)
        {
            var sala = await _context.Salas

                .AsNoTracking()

                .Include(x =>
                    x.JugadorCreador
                )

                .FirstOrDefaultAsync(x =>
                    x.SalaId == id
                );


            if (sala == null)
            {
                return NotFound(
                    "Sala no encontrada."
                );
            }


            if (
                sala.EstadoSala == "Cerrada" ||
                sala.EstadoSala == "Finalizada"
            )
            {
                return NotFound(
                    "La sala ya no está disponible."
                );
            }


            return Ok(
                ConvertirSala(sala)
            );
        }


        /* =====================================================
           BUSCAR POR CÓDIGO
        ===================================================== */

        [HttpGet("codigo/{codigo}")]
        public async Task<ActionResult<SalaRespuestaDTO>>
            ObtenerSalaPorCodigo(string codigo)
        {
            var codigoLimpio =
                codigo
                    .Trim()
                    .ToUpperInvariant();


            var sala = await _context.Salas

                .AsNoTracking()

                .Include(x =>
                    x.JugadorCreador
                )

                .FirstOrDefaultAsync(x =>
                    x.CodigoSala == codigoLimpio &&
                    x.EstadoSala != "Cerrada" &&
                    x.EstadoSala != "Finalizada"
                );


            if (sala == null)
            {
                return NotFound(
                    "Sala no encontrada."
                );
            }


            return Ok(
                ConvertirSala(sala)
            );
        }


        /* =====================================================
           CREAR SALA
        ===================================================== */

        [HttpPost]
        public async Task<ActionResult<SalaRespuestaDTO>>
            CrearSala(
                SalaCrearDTO request
            )
        {
            if (request.JugadorCreadorId <= 0)
            {
                return BadRequest(
                    "El identificador del jugador no es válido."
                );
            }


            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(x =>
                    x.UsuarioId ==
                        request.JugadorCreadorId
                );


            if (
                usuario == null ||
                !string.Equals(
                    usuario.EstadoCuenta,
                    "Activo",
                    StringComparison.OrdinalIgnoreCase
                )
            )
            {
                return BadRequest(
                    "El jugador creador no existe o no está activo."
                );
            }


            /*
             * Cerramos cualquier sala anterior del mismo jugador.
             *
             * De esta forma nunca quedan dos salas abiertas
             * pertenecientes al mismo creador.
             */
            var salasAnteriores =
                await _context.Salas

                    .Where(x =>
                        x.JugadorCreadorId ==
                            request.JugadorCreadorId &&
                        x.EstadoSala != "Cerrada" &&
                        x.EstadoSala != "Finalizada"
                    )

                    .ToListAsync();


            if (salasAnteriores.Count > 0)
            {
                foreach (
                    var salaAnterior
                    in salasAnteriores
                )
                {
                    salaAnterior.EstadoSala =
                        "Cerrada";
                }

                await _context.SaveChangesAsync();
            }


            var sala = new Sala
            {
                CodigoSala =
                    await GenerarCodigoSalaUnico(),

                JugadorCreadorId =
                    request.JugadorCreadorId,

                EstadoSala =
                    "Esperando",

                /*
                 * El creador ya cuenta como jugador.
                 */
                JugadoresActuales =
                    1,

                MaxJugadores =
                    4,

                FechaCreacion =
                    DateTime.Now
            };


            _context.Salas.Add(sala);

            await _context.SaveChangesAsync();


            /*
             * Consultamos nuevamente para incluir los
             * datos del creador.
             */
            var salaCreada =
                await _context.Salas

                    .AsNoTracking()

                    .Include(x =>
                        x.JugadorCreador
                    )

                    .FirstAsync(x =>
                        x.SalaId ==
                            sala.SalaId
                    );


            return Ok(
                ConvertirSala(salaCreada)
            );
        }


        /* =====================================================
           UNIRSE A UNA SALA
        ===================================================== */

        [HttpPost("{id:int}/unirse/{usuarioId:int}")]
        public async Task<IActionResult>
            UnirseSala(
                int id,
                int usuarioId
            )
        {
            var sala =
                await _context.Salas
                    .FirstOrDefaultAsync(x =>
                        x.SalaId == id
                    );


            if (sala == null)
            {
                return NotFound(
                    "Sala no encontrada."
                );
            }


            if (
                sala.EstadoSala == "Cerrada" ||
                sala.EstadoSala == "Finalizada"
            )
            {
                return BadRequest(
                    "La sala ya no está disponible."
                );
            }


            /*
             * El creador ya fue contado al crear la sala.
             */
            if (
                sala.JugadorCreadorId ==
                usuarioId
            )
            {
                return Ok(
                    "El creador ya pertenece a la sala."
                );
            }


            var usuarioExiste =
                await _context.Usuarios
                    .AnyAsync(x =>
                        x.UsuarioId ==
                            usuarioId &&
                        x.EstadoCuenta ==
                            "Activo"
                    );


            if (!usuarioExiste)
            {
                return BadRequest(
                    "El usuario no existe o no está activo."
                );
            }


            /*
             * Sala llena.
             */
            if (
                sala.JugadoresActuales >=
                sala.MaxJugadores
            )
            {
                var yaEnEspera =
                    await _context.ListaEsperas
                        .AnyAsync(x =>
                            x.UsuarioId ==
                                usuarioId &&
                            x.EstadoEspera ==
                                "Pendiente"
                        );


                if (!yaEnEspera)
                {
                    _context.ListaEsperas.Add(
                        new ListaEspera
                        {
                            UsuarioId =
                                usuarioId,

                            FechaIngreso =
                                DateTime.Now,

                            EstadoEspera =
                                "Pendiente"
                        }
                    );

                    await _context.SaveChangesAsync();
                }


                return Conflict(
                    "La sala está llena. El jugador fue enviado a la lista de espera."
                );
            }


            sala.JugadoresActuales++;


            if (
                sala.JugadoresActuales >=
                sala.MaxJugadores
            )
            {
                sala.JugadoresActuales =
                    sala.MaxJugadores;

                sala.EstadoSala =
                    "Completa";
            }


            await _context.SaveChangesAsync();


            return Ok(
                "Jugador agregado a la sala correctamente."
            );
        }


        /* =====================================================
           ABANDONAR SALA

           IMPORTANTE:

           - Si sale el creador:
             se cierra toda la sala.

           - Si sale otro jugador:
             baja únicamente el contador.

           Luego, cuando hagamos Lobby, este será el endpoint
           que llamaremos al tocar "Salir".
        ===================================================== */

        [HttpPost("{id:int}/abandonar/{usuarioId:int}")]
        public async Task<IActionResult>
            AbandonarSala(
                int id,
                int usuarioId
            )
        {
            var sala =
                await _context.Salas
                    .FirstOrDefaultAsync(x =>
                        x.SalaId == id
                    );


            if (sala == null)
            {
                /*
                 * No se considera un error grave.
                 *
                 * Si ya fue eliminada/cerrada,
                 * el objetivo de salir ya se cumplió.
                 */
                return NoContent();
            }


            /*
             * EL CREADOR SALIÓ.
             *
             * Cerramos la sala completa.
             */
            if (
                sala.JugadorCreadorId ==
                usuarioId
            )
            {
                sala.EstadoSala =
                    "Cerrada";

                sala.JugadoresActuales =
                    0;


                await _context.SaveChangesAsync();


                return NoContent();
            }


            /*
             * Invitado.
             *
             * Nunca permitimos bajar de 1 porque el creador
             * todavía permanece en la sala.
             */
            if (
                sala.JugadoresActuales > 1
            )
            {
                sala.JugadoresActuales--;
            }


            /*
             * Si estaba completa vuelve a estar disponible.
             */
            if (
                sala.EstadoSala == "Completa"
            )
            {
                sala.EstadoSala =
                    "Esperando";
            }


            await _context.SaveChangesAsync();


            return NoContent();
        }


        /* =====================================================
           CERRAR SALA MANUALMENTE
        ===================================================== */

        [HttpPut("{id:int}/cerrar")]
        public async Task<IActionResult>
            CerrarSala(int id)
        {
            var sala =
                await _context.Salas
                    .FirstOrDefaultAsync(x =>
                        x.SalaId == id
                    );


            if (sala == null)
            {
                return NotFound(
                    "Sala no encontrada."
                );
            }


            sala.EstadoSala =
                "Cerrada";

            sala.JugadoresActuales =
                0;


            await _context.SaveChangesAsync();


            return NoContent();
        }


        /* =====================================================
           LIMPIAR SALAS VIEJAS

           Es una protección adicional para salas que quedaron
           abandonadas porque el usuario cerró completamente
           la aplicación.
        ===================================================== */

        private async Task CerrarSalasAntiguas()
        {
            var limite =
                DateTime.Now.Subtract(
                    TiempoMaximoSala
                );


            var salasAntiguas =
                await _context.Salas

                    .Where(x =>
                        x.EstadoSala != "Cerrada" &&
                        x.EstadoSala != "Finalizada" &&
                        x.FechaCreacion < limite
                    )

                    .ToListAsync();


            if (salasAntiguas.Count == 0)
            {
                return;
            }


            foreach (
                var sala
                in salasAntiguas
            )
            {
                sala.EstadoSala =
                    "Cerrada";

                sala.JugadoresActuales =
                    0;
            }


            await _context.SaveChangesAsync();
        }


        /* =====================================================
           GENERAR CÓDIGO ÚNICO
        ===================================================== */

        private async Task<string>
            GenerarCodigoSalaUnico()
        {
            string codigo;


            do
            {
                codigo =
                    GenerarCodigoSala();
            }
            while (
                await _context.Salas
                    .AnyAsync(x =>
                        x.CodigoSala ==
                            codigo
                    )
            );


            return codigo;
        }


        private static string
            GenerarCodigoSala()
        {
            return
                $"PAC{Random.Shared.Next(1000, 10000)}";
        }


        /* =====================================================
           CONVERSIÓN
        ===================================================== */

        private static SalaRespuestaDTO
            ConvertirSala(
                Sala sala
            )
        {
            return new SalaRespuestaDTO
            {
                SalaId =
                    sala.SalaId,

                CodigoSala =
                    sala.CodigoSala,

                JugadorCreadorId =
                    sala.JugadorCreadorId,

                NombreCreador =
                    sala.JugadorCreador?.NombreUsuario
                    ?? string.Empty,

                EstadoSala =
                    sala.EstadoSala,

                JugadoresActuales =
                    sala.JugadoresActuales,

                MaxJugadores =
                    sala.MaxJugadores,

                FechaCreacion =
                    sala.FechaCreacion
            };
        }
    }
}