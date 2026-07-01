using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LogrosController : ControllerBase
    {
        private readonly VentasContext _context;

        public LogrosController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<LogroRespuestaDTO>>> Listar()
        {
            var datos = await _context.Logros.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<LogroRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.Logros.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<LogroRespuestaDTO>> Crear(LogroCrearDTO request)
        {
            var entidad = new Logro
            {
                NombreLogro = request.NombreLogro,
                Descripcion = request.Descripcion,
                RecompensaOro = request.RecompensaOro,
            };

            _context.Logros.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.LogroId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, LogroActualizarDTO request)
        {
            var entidad = await _context.Logros.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.NombreLogro = request.NombreLogro;
            entidad.Descripcion = request.Descripcion;
            entidad.RecompensaOro = request.RecompensaOro;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.Logros.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.Logros.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static LogroRespuestaDTO ConvertirRespuesta(Logro entidad)
        {
            return new LogroRespuestaDTO
            {
                LogroId = entidad.LogroId,
                NombreLogro = entidad.NombreLogro,
                Descripcion = entidad.Descripcion,
                RecompensaOro = entidad.RecompensaOro,
            };
        }
    }
}
