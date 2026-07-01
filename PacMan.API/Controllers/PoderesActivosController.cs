using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PoderesActivosController : ControllerBase
    {
        private readonly VentasContext _context;

        public PoderesActivosController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PoderesActivoRespuestaDTO>>> Listar()
        {
            var datos = await _context.PoderesActivos.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<PoderesActivoRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.PoderesActivos.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<PoderesActivoRespuestaDTO>> Crear(PoderesActivoCrearDTO request)
        {
            var entidad = new PoderesActivo
            {
                UsuarioId = request.UsuarioId,
                FrutaId = request.FrutaId,
                FechaInicio = request.FechaInicio,
                FechaFin = request.FechaFin,
                Activo = request.Activo,
            };

            _context.PoderesActivos.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.PoderActivoId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, PoderesActivoActualizarDTO request)
        {
            var entidad = await _context.PoderesActivos.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.UsuarioId = request.UsuarioId;
            entidad.FrutaId = request.FrutaId;
            entidad.FechaInicio = request.FechaInicio;
            entidad.FechaFin = request.FechaFin;
            entidad.Activo = request.Activo;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.PoderesActivos.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.PoderesActivos.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static PoderesActivoRespuestaDTO ConvertirRespuesta(PoderesActivo entidad)
        {
            return new PoderesActivoRespuestaDTO
            {
                PoderActivoId = entidad.PoderActivoId,
                UsuarioId = entidad.UsuarioId,
                FrutaId = entidad.FrutaId,
                FechaInicio = entidad.FechaInicio,
                FechaFin = entidad.FechaFin,
                Activo = entidad.Activo,
            };
        }
    }
}
