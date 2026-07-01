using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioSkinsController : ControllerBase
    {
        private readonly VentasContext _context;

        public UsuarioSkinsController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioSkinRespuestaDTO>>> Listar()
        {
            var datos = await _context.UsuarioSkins.AsNoTracking().ToListAsync();
            return Ok(datos.Select(ConvertirRespuesta));
        }

        [HttpGet("{id}")] 
        public async Task<ActionResult<UsuarioSkinRespuestaDTO>> Buscar(int id)
        {
            var entidad = await _context.UsuarioSkins.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }
            return Ok(ConvertirRespuesta(entidad));
        }

        [HttpPost]
        public async Task<ActionResult<UsuarioSkinRespuestaDTO>> Crear(UsuarioSkinCrearDTO request)
        {
            var entidad = new UsuarioSkin
            {
                UsuarioId = request.UsuarioId,
                SkinId = request.SkinId,
                Equipada = request.Equipada,
                FechaObtencion = request.FechaObtencion,
            };

            _context.UsuarioSkins.Add(entidad);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(Buscar), new { id = entidad.UsuarioSkinId }, ConvertirRespuesta(entidad));
        }

        [HttpPut("{id}")] 
        public async Task<IActionResult> Actualizar(int id, UsuarioSkinActualizarDTO request)
        {
            var entidad = await _context.UsuarioSkins.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            entidad.UsuarioId = request.UsuarioId;
            entidad.SkinId = request.SkinId;
            entidad.Equipada = request.Equipada;
            entidad.FechaObtencion = request.FechaObtencion;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")] 
        public async Task<IActionResult> Eliminar(int id)
        {
            var entidad = await _context.UsuarioSkins.FindAsync(id);
            if (entidad == null)
            {
                return NotFound("Registro no encontrado.");
            }

            _context.UsuarioSkins.Remove(entidad);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static UsuarioSkinRespuestaDTO ConvertirRespuesta(UsuarioSkin entidad)
        {
            return new UsuarioSkinRespuestaDTO
            {
                UsuarioSkinId = entidad.UsuarioSkinId,
                UsuarioId = entidad.UsuarioId,
                SkinId = entidad.SkinId,
                Equipada = entidad.Equipada,
                FechaObtencion = entidad.FechaObtencion,
            };
        }
    }
}
