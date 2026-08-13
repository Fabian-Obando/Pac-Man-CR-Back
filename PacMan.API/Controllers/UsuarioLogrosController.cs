using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioLogrosController : ControllerBase
    {
        private readonly VentasContext _context;

        public UsuarioLogrosController(
            VentasContext context)
        {
            _context = context;
        }


        /* =========================================================
           LISTAR TODOS
        ========================================================= */

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioLogroRespuestaDTO>>> Listar()
        {
            var datos =
                await _context.UsuarioLogros
                    .AsNoTracking()
                    .ToListAsync();


            return Ok(
                datos.Select(ConvertirRespuesta)
            );
        }


        /* =========================================================
           LOGROS DE UN USUARIO

           Devuelve únicamente los logros desbloqueados
           por ese jugador.
        ========================================================= */

        [HttpGet("usuario/{usuarioId:int}")]
        public async Task<ActionResult<IEnumerable<UsuarioLogroDetalleDTO>>> ObtenerPorUsuario(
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


            var logros =
                await _context.UsuarioLogros
                    .AsNoTracking()
                    .Include(x => x.Logro)
                    .Where(x =>
                        x.UsuarioId == usuarioId)
                    .OrderByDescending(x =>
                        x.FechaDesbloqueo)
                    .Select(x =>
                        new UsuarioLogroDetalleDTO
                        {
                            UsuarioLogroId =
                                x.UsuarioLogroId,

                            UsuarioId =
                                x.UsuarioId,

                            LogroId =
                                x.LogroId,

                            NombreLogro =
                                x.Logro.NombreLogro,

                            Descripcion =
                                x.Logro.Descripcion,

                            RecompensaOro =
                                x.Logro.RecompensaOro,

                            FechaDesbloqueo =
                                x.FechaDesbloqueo
                        }
                    )
                    .ToListAsync();


            return Ok(logros);
        }


        /* =========================================================
           BUSCAR POR ID
        ========================================================= */

        [HttpGet("{id:int}")]
        public async Task<ActionResult<UsuarioLogroRespuestaDTO>> Buscar(
            int id)
        {
            var entidad =
                await _context.UsuarioLogros
                    .FindAsync(id);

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
           CREAR
        ========================================================= */

        [HttpPost]
        public async Task<ActionResult<UsuarioLogroRespuestaDTO>> Crear(
            UsuarioLogroCrearDTO request)
        {
            var yaExiste =
                await _context.UsuarioLogros
                    .AnyAsync(x =>
                        x.UsuarioId ==
                            request.UsuarioId &&
                        x.LogroId ==
                            request.LogroId);

            if (yaExiste)
            {
                return Conflict(
                    "El usuario ya posee este logro."
                );
            }


            var entidad =
                new UsuarioLogro
                {
                    UsuarioId =
                        request.UsuarioId,

                    LogroId =
                        request.LogroId,

                    FechaDesbloqueo =
                        request.FechaDesbloqueo
                };


            _context.UsuarioLogros.Add(
                entidad
            );

            await _context.SaveChangesAsync();


            return CreatedAtAction(
                nameof(Buscar),
                new
                {
                    id =
                        entidad.UsuarioLogroId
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
            UsuarioLogroActualizarDTO request)
        {
            var entidad =
                await _context.UsuarioLogros
                    .FindAsync(id);

            if (entidad == null)
            {
                return NotFound(
                    "Registro no encontrado."
                );
            }


            entidad.UsuarioId =
                request.UsuarioId;

            entidad.LogroId =
                request.LogroId;

            entidad.FechaDesbloqueo =
                request.FechaDesbloqueo;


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
                await _context.UsuarioLogros
                    .FindAsync(id);

            if (entidad == null)
            {
                return NotFound(
                    "Registro no encontrado."
                );
            }


            _context.UsuarioLogros.Remove(
                entidad
            );

            await _context.SaveChangesAsync();


            return NoContent();
        }


        /* =========================================================
           CONVERTIR
        ========================================================= */

        private static UsuarioLogroRespuestaDTO ConvertirRespuesta(
            UsuarioLogro entidad)
        {
            return new UsuarioLogroRespuestaDTO
            {
                UsuarioLogroId =
                    entidad.UsuarioLogroId,

                UsuarioId =
                    entidad.UsuarioId,

                LogroId =
                    entidad.LogroId,

                FechaDesbloqueo =
                    entidad.FechaDesbloqueo
            };
        }
    }
}