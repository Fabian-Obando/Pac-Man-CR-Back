using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RecompensasController : ControllerBase
    {
        private readonly VentasContext _context;

        public RecompensasController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RecompensaRespuestaDTO>>> Listar()
        {
            var datos = await _context.Recompensas.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<RecompensaRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.Recompensas.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<RecompensaRespuestaDTO>> Crear(RecompensaCrearDTO request)
        {
            var entidad = new Recompensa
            {
                Nombre = request.Nombre,
                Descripcion = request.Descripcion,
                OroOtorgado = request.OroOtorgado,
            };

            _context.Recompensas.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.RecompensaId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, RecompensaActualizarDTO request)
        {
            var entidad = await _context.Recompensas.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.Nombre = request.Nombre;
            entidad.Descripcion = request.Descripcion;
            entidad.OroOtorgado = request.OroOtorgado;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.Recompensas.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.Recompensas.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static RecompensaRespuestaDTO ConvertirRespuesta(Recompensa entidad)
        {
            return new RecompensaRespuestaDTO
            {
                RecompensaId = entidad.RecompensaId,
                Nombre = entidad.Nombre,
                Descripcion = entidad.Descripcion,
                OroOtorgado = entidad.OroOtorgado,
            };
        }
    }
}
