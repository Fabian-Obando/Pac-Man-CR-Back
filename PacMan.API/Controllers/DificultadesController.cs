using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DificultadesController : ControllerBase
    {
        private readonly VentasContext _context;

        public DificultadesController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DificultadeRespuestaDTO>>> Listar()
        {
            var datos = await _context.Dificultades.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<DificultadeRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.Dificultades.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<DificultadeRespuestaDTO>> Crear(DificultadeCrearDTO request)
        {
            var entidad = new Dificultade
            {
                NombreDificultad = request.NombreDificultad,
                MultiplicadorOro = request.MultiplicadorOro,
                VelocidadBots = request.VelocidadBots,
            };

            _context.Dificultades.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.DificultadId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, DificultadeActualizarDTO request)
        {
            var entidad = await _context.Dificultades.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.NombreDificultad = request.NombreDificultad;
            entidad.MultiplicadorOro = request.MultiplicadorOro;
            entidad.VelocidadBots = request.VelocidadBots;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.Dificultades.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.Dificultades.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static DificultadeRespuestaDTO ConvertirRespuesta(Dificultade entidad)
        {
            return new DificultadeRespuestaDTO
            {
                DificultadId = entidad.DificultadId,
                NombreDificultad = entidad.NombreDificultad,
                MultiplicadorOro = entidad.MultiplicadorOro,
                VelocidadBots = entidad.VelocidadBots,
            };
        }
    }
}
