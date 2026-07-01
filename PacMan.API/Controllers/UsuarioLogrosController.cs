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

        public UsuarioLogrosController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioLogroRespuestaDTO>>> Listar()
        {
            var datos = await _context.UsuarioLogros.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<UsuarioLogroRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.UsuarioLogros.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<UsuarioLogroRespuestaDTO>> Crear(UsuarioLogroCrearDTO request)
        {
            var entidad = new UsuarioLogro
            {
                UsuarioId = request.UsuarioId,
                LogroId = request.LogroId,
                FechaDesbloqueo = request.FechaDesbloqueo,
            };

            _context.UsuarioLogros.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.UsuarioLogroId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, UsuarioLogroActualizarDTO request)
        {
            var entidad = await _context.UsuarioLogros.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.UsuarioId = request.UsuarioId;
            entidad.LogroId = request.LogroId;
            entidad.FechaDesbloqueo = request.FechaDesbloqueo;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.UsuarioLogros.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.UsuarioLogros.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static UsuarioLogroRespuestaDTO ConvertirRespuesta(UsuarioLogro entidad)
        {
            return new UsuarioLogroRespuestaDTO
            {
                UsuarioLogroId = entidad.UsuarioLogroId,
                UsuarioId = entidad.UsuarioId,
                LogroId = entidad.LogroId,
                FechaDesbloqueo = entidad.FechaDesbloqueo,
            };
        }
    }
}
