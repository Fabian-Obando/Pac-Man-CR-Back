using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MapasController : ControllerBase
    {
        private readonly VentasContext _context;

        public MapasController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MapaRespuestaDTO>>> Listar()
        {
            var datos = await _context.Mapas.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<MapaRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.Mapas.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<MapaRespuestaDTO>> Crear(MapaCrearDTO request)
        {
            var entidad = new Mapa
            {
                NombreMapa = request.NombreMapa,
                Descripcion = request.Descripcion,
                NivelComplejidad = request.NivelComplejidad,
            };

            _context.Mapas.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.MapaId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, MapaActualizarDTO request)
        {
            var entidad = await _context.Mapas.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.NombreMapa = request.NombreMapa;
            entidad.Descripcion = request.Descripcion;
            entidad.NivelComplejidad = request.NivelComplejidad;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.Mapas.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.Mapas.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static MapaRespuestaDTO ConvertirRespuesta(Mapa entidad)
        {
            return new MapaRespuestaDTO
            {
                MapaId = entidad.MapaId,
                NombreMapa = entidad.NombreMapa,
                Descripcion = entidad.Descripcion,
                NivelComplejidad = entidad.NivelComplejidad,
            };
        }
    }
}
