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

        public EstadisticasJugadorsController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EstadisticasJugadorRespuestaDTO>>> Listar()
        {
            var datos = await _context.EstadisticasJugadors.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<EstadisticasJugadorRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.EstadisticasJugadors.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<EstadisticasJugadorRespuestaDTO>> Crear(EstadisticasJugadorCrearDTO request)
        {
            var entidad = new EstadisticasJugador
            {
                UsuarioId = request.UsuarioId,
                PartidasJugadas = request.PartidasJugadas,
                PartidasGanadas = request.PartidasGanadas,
                PartidasPerdidas = request.PartidasPerdidas,
                FrutasConsumidas = request.FrutasConsumidas,
                OroGanado = request.OroGanado,
            };

            _context.EstadisticasJugadors.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.EstadisticaId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, EstadisticasJugadorActualizarDTO request)
        {
            var entidad = await _context.EstadisticasJugadors.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.UsuarioId = request.UsuarioId;
            entidad.PartidasJugadas = request.PartidasJugadas;
            entidad.PartidasGanadas = request.PartidasGanadas;
            entidad.PartidasPerdidas = request.PartidasPerdidas;
            entidad.FrutasConsumidas = request.FrutasConsumidas;
            entidad.OroGanado = request.OroGanado;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.EstadisticasJugadors.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.EstadisticasJugadors.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static EstadisticasJugadorRespuestaDTO ConvertirRespuesta(EstadisticasJugador entidad)
        {
            return new EstadisticasJugadorRespuestaDTO
            {
                EstadisticaId = entidad.EstadisticaId,
                UsuarioId = entidad.UsuarioId,
                PartidasJugadas = entidad.PartidasJugadas,
                PartidasGanadas = entidad.PartidasGanadas,
                PartidasPerdidas = entidad.PartidasPerdidas,
                FrutasConsumidas = entidad.FrutasConsumidas,
                OroGanado = entidad.OroGanado,
            };
        }
    }
}
