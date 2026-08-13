using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EstadisticasJugadorsController : ControllerBase
    {
        private readonly VentasContext _context;

        public EstadisticasJugadorsController(
            VentasContext context)
        {
            _context = context;
        }


        /* =========================================================
           LISTAR TODAS
        ========================================================= */

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EstadisticasJugadorRespuestaDTO>>> Listar()
        {
            var datos =
                await _context.EstadisticasJugadors
                    .AsNoTracking()
                    .ToListAsync();

            return Ok(
                datos.Select(ConvertirRespuesta)
            );
        }


        /* =========================================================
           BUSCAR POR ID DE ESTADÍSTICA
        ========================================================= */

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EstadisticasJugadorRespuestaDTO>> Buscar(
            int id)
        {
            var entidad =
                await _context.EstadisticasJugadors
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.EstadisticaId == id);

            if (entidad == null)
            {
                return NotFound(
                    "Registro no encontrado."
                );
            }

            return Ok(
                ConvertirRespuesta(entidad)
            );
        }


        /* =========================================================
           ESTADÍSTICAS DE UN USUARIO

           Este endpoint será utilizado por:
           - Perfil
           - Ranking
           - Futuras pantallas de resultados
        ========================================================= */

        [HttpGet("usuario/{usuarioId:int}")]
        public async Task<ActionResult<EstadisticasJugadorRespuestaDTO>> ObtenerPorUsuario(
            int usuarioId)
        {
            if (usuarioId <= 0)
            {
                return BadRequest(
                    "El identificador del usuario no es válido."
                );
            }


            var usuarioExiste =
                await _context.Usuarios
                    .AsNoTracking()
                    .AnyAsync(x =>
                        x.UsuarioId == usuarioId);

            if (!usuarioExiste)
            {
                return NotFound(
                    "Usuario no encontrado."
                );
            }


            var estadisticas =
                await _context.EstadisticasJugadors
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x =>
                        x.UsuarioId == usuarioId);


            /*
             * Un jugador nuevo puede no haber jugado
             * ninguna partida todavía.
             *
             * En ese caso devolvemos estadísticas en cero.
             */
            if (estadisticas == null)
            {
                return Ok(
                    new EstadisticasJugadorRespuestaDTO
                    {
                        EstadisticaId = 0,
                        UsuarioId = usuarioId,
                        PartidasJugadas = 0,
                        PartidasGanadas = 0,
                        PartidasPerdidas = 0,
                        FrutasConsumidas = 0,
                        OroGanado = 0
                    }
                );
            }


            return Ok(
                ConvertirRespuesta(
                    estadisticas
                )
            );
        }


        /* =========================================================
           CREAR
        ========================================================= */

        [HttpPost]
        public async Task<ActionResult<EstadisticasJugadorRespuestaDTO>> Crear(
            EstadisticasJugadorCrearDTO request)
        {
            var usuarioExiste =
                await _context.Usuarios
                    .AnyAsync(x =>
                        x.UsuarioId == request.UsuarioId);

            if (!usuarioExiste)
            {
                return NotFound(
                    "Usuario no encontrado."
                );
            }


            var yaExiste =
                await _context.EstadisticasJugadors
                    .AnyAsync(x =>
                        x.UsuarioId == request.UsuarioId);

            if (yaExiste)
            {
                return Conflict(
                    "El usuario ya posee un registro de estadísticas."
                );
            }


            var entidad =
                new EstadisticasJugador
                {
                    UsuarioId =
                        request.UsuarioId,

                    PartidasJugadas =
                        request.PartidasJugadas,

                    PartidasGanadas =
                        request.PartidasGanadas,

                    PartidasPerdidas =
                        request.PartidasPerdidas,

                    FrutasConsumidas =
                        request.FrutasConsumidas,

                    OroGanado =
                        request.OroGanado
                };


            _context.EstadisticasJugadors.Add(
                entidad
            );

            await _context.SaveChangesAsync();


            return CreatedAtAction(
                nameof(Buscar),
                new
                {
                    id =
                        entidad.EstadisticaId
                },
                ConvertirRespuesta(entidad)
            );
        }


        /* =========================================================
           ACTUALIZAR
        ========================================================= */

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Actualizar(
            int id,
            EstadisticasJugadorActualizarDTO request)
        {
            var entidad =
                await _context.EstadisticasJugadors
                    .FindAsync(id);

            if (entidad == null)
            {
                return NotFound(
                    "Registro no encontrado."
                );
            }


            entidad.UsuarioId =
                request.UsuarioId;

            entidad.PartidasJugadas =
                request.PartidasJugadas;

            entidad.PartidasGanadas =
                request.PartidasGanadas;

            entidad.PartidasPerdidas =
                request.PartidasPerdidas;

            entidad.FrutasConsumidas =
                request.FrutasConsumidas;

            entidad.OroGanado =
                request.OroGanado;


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
                await _context.EstadisticasJugadors
                    .FindAsync(id);

            if (entidad == null)
            {
                return NotFound(
                    "Registro no encontrado."
                );
            }


            _context.EstadisticasJugadors.Remove(
                entidad
            );

            await _context.SaveChangesAsync();


            return NoContent();
        }


        /* =========================================================
           CONVERSIÓN
        ========================================================= */

        private static EstadisticasJugadorRespuestaDTO ConvertirRespuesta(
            EstadisticasJugador entidad)
        {
            return new EstadisticasJugadorRespuestaDTO
            {
                EstadisticaId =
                    entidad.EstadisticaId,

                UsuarioId =
                    entidad.UsuarioId,

                PartidasJugadas =
                    entidad.PartidasJugadas,

                PartidasGanadas =
                    entidad.PartidasGanadas,

                PartidasPerdidas =
                    entidad.PartidasPerdidas,

                FrutasConsumidas =
                    entidad.FrutasConsumidas,

                OroGanado =
                    entidad.OroGanado
            };
        }
    }
}