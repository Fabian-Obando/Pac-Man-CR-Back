using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RankingGlobalsController : ControllerBase
    {
        private readonly VentasContext _context;


        public RankingGlobalsController(
            VentasContext context)
        {
            _context = context;
        }


        /* =========================================================
           RANKING GLOBAL

           Se ordena automáticamente por puntos.
        ========================================================= */

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RankingGlobalRespuestaDTO>>>
            Listar()
        {
            var datos =
                await _context.RankingGlobals
                    .AsNoTracking()
                    .Include(x =>
                        x.Usuario)
                    .OrderByDescending(x =>
                        x.Puntos)
                    .ThenBy(x =>
                        x.FechaActualizacion)
                    .ToListAsync();


            var respuesta =
                datos
                    .Select(
                        (entidad, indice) =>
                            new RankingGlobalRespuestaDTO
                            {
                                RankingId =
                                    entidad.RankingId,

                                UsuarioId =
                                    entidad.UsuarioId,

                                NombreUsuario =
                                    entidad.Usuario
                                        .NombreUsuario,

                                FotoPerfil =
                                    entidad.Usuario
                                        .FotoPerfil,

                                Nivel =
                                    entidad.Usuario
                                        .Nivel,

                                Puntos =
                                    entidad.Puntos,

                                /*
                                 * Calculamos la posición real
                                 * según los puntos.
                                 */
                                PosicionActual =
                                    indice + 1,

                                FechaActualizacion =
                                    entidad.FechaActualizacion
                            }
                    )
                    .ToList();


            return Ok(respuesta);
        }


        /* =========================================================
           RANKING DEL USUARIO
        ========================================================= */

        [HttpGet("usuario/{usuarioId:int}")]
        public async Task<ActionResult<RankingGlobalRespuestaDTO>>
            ObtenerUsuario(
                int usuarioId)
        {
            var ranking =
                await _context.RankingGlobals
                    .AsNoTracking()
                    .Include(x =>
                        x.Usuario)
                    .FirstOrDefaultAsync(x =>
                        x.UsuarioId == usuarioId);


            if (ranking == null)
            {
                return NotFound(
                    "El usuario todavía no posee información en el ranking."
                );
            }


            var posicion =
                await _context.RankingGlobals
                    .CountAsync(x =>
                        x.Puntos >
                        ranking.Puntos)
                + 1;


            return Ok(
                new RankingGlobalRespuestaDTO
                {
                    RankingId =
                        ranking.RankingId,

                    UsuarioId =
                        ranking.UsuarioId,

                    NombreUsuario =
                        ranking.Usuario.NombreUsuario,

                    FotoPerfil =
                        ranking.Usuario.FotoPerfil,

                    Nivel =
                        ranking.Usuario.Nivel,

                    Puntos =
                        ranking.Puntos,

                    PosicionActual =
                        posicion,

                    FechaActualizacion =
                        ranking.FechaActualizacion
                }
            );
        }


        /* =========================================================
           CREAR
        ========================================================= */

        [HttpPost]
        public async Task<ActionResult<RankingGlobalRespuestaDTO>>
            Crear(
                RankingGlobalCrearDTO request)
        {
            var existe =
                await _context.RankingGlobals
                    .AnyAsync(x =>
                        x.UsuarioId ==
                        request.UsuarioId);


            if (existe)
            {
                return Conflict(
                    "El usuario ya posee un registro de ranking."
                );
            }


            var usuario =
                await _context.Usuarios
                    .FindAsync(
                        request.UsuarioId
                    );


            if (usuario == null)
            {
                return NotFound(
                    "Usuario no encontrado."
                );
            }


            var entidad =
                new RankingGlobal
                {
                    UsuarioId =
                        request.UsuarioId,

                    Puntos =
                        Math.Max(
                            0,
                            request.Puntos
                        ),

                    PosicionActual =
                        null,

                    FechaActualizacion =
                        DateTime.Now
                };


            _context.RankingGlobals.Add(
                entidad
            );


            await _context.SaveChangesAsync();


            return Ok(
                new
                {
                    mensaje =
                        "Ranking creado correctamente."
                }
            );
        }


        /* =========================================================
           ACTUALIZAR
        ========================================================= */

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Actualizar(
            int id,
            RankingGlobalActualizarDTO request)
        {
            var entidad =
                await _context.RankingGlobals
                    .FindAsync(id);


            if (entidad == null)
            {
                return NotFound(
                    "Registro no encontrado."
                );
            }


            entidad.Puntos =
                Math.Max(
                    0,
                    request.Puntos
                );


            entidad.FechaActualizacion =
                DateTime.Now;


            await _context.SaveChangesAsync();


            return NoContent();
        }


        /* =========================================================
           ELIMINAR
        ========================================================= */

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Eliminar(
            int id)
        {
            var entidad =
                await _context.RankingGlobals
                    .FindAsync(id);


            if (entidad == null)
            {
                return NotFound(
                    "Registro no encontrado."
                );
            }


            _context.RankingGlobals.Remove(
                entidad
            );


            await _context.SaveChangesAsync();


            return NoContent();
        }
    }
}