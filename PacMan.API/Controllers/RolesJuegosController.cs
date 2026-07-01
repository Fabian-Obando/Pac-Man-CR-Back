using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RolesJuegosController : ControllerBase
    {
        private readonly VentasContext _context;

        public RolesJuegosController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<RolesJuegoRespuestaDTO>>> Listar()
        {
            var datos = await _context.RolesJuegos.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<RolesJuegoRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.RolesJuegos.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<RolesJuegoRespuestaDTO>> Crear(RolesJuegoCrearDTO request)
        {
            var entidad = new RolesJuego
            {
                NombreRol = request.NombreRol,
                Descripcion = request.Descripcion,
            };

            _context.RolesJuegos.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.RolId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, RolesJuegoActualizarDTO request)
        {
            var entidad = await _context.RolesJuegos.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.NombreRol = request.NombreRol;
            entidad.Descripcion = request.Descripcion;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.RolesJuegos.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.RolesJuegos.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static RolesJuegoRespuestaDTO ConvertirRespuesta(RolesJuego entidad)
        {
            return new RolesJuegoRespuestaDTO
            {
                RolId = entidad.RolId,
                NombreRol = entidad.NombreRol,
                Descripcion = entidad.Descripcion,
            };
        }
    }
}
