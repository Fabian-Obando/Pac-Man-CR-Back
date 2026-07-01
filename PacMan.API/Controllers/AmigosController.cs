using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AmigosController : ControllerBase
    {
        private readonly VentasContext _context;

        public AmigosController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet("usuario/{usuarioId}")]
        public async Task<ActionResult<IEnumerable<AmigoRespuestaDTO>>> ObtenerAmigosPorUsuario(int usuarioId)
        {
            var amigos = await _context.Amigos
                .Where(x => x.UsuarioId == usuarioId || x.UsuarioAmigoId == usuarioId)
                .Select(amigo => new AmigoRespuestaDTO
                {
                    AmigoId = amigo.AmigoId,
                    UsuarioId = amigo.UsuarioId,
                    UsuarioAmigoId = amigo.UsuarioAmigoId,
                    FechaAgregado = amigo.FechaAgregado,
                    EstadoAmistad = amigo.EstadoAmistad
                })
                .ToListAsync();

            return Ok(amigos);
        }

        [HttpPost("solicitud")]
        public async Task<IActionResult> EnviarSolicitud(SolicitudAmigoDTO request)
        {
            if (request.UsuarioId == request.UsuarioAmigoId)
            {
                return BadRequest("No puedes agregarte a ti mismo como amigo.");
            }

            var usuariosExisten = await _context.Usuarios.CountAsync(x =>
                x.UsuarioId == request.UsuarioId || x.UsuarioId == request.UsuarioAmigoId);

            if (usuariosExisten < 2)
            {
                return BadRequest("Uno de los usuarios no existe.");
            }

            var solicitudExiste = await _context.Amigos.AnyAsync(x =>
                (x.UsuarioId == request.UsuarioId && x.UsuarioAmigoId == request.UsuarioAmigoId) ||
                (x.UsuarioId == request.UsuarioAmigoId && x.UsuarioAmigoId == request.UsuarioId));

            if (solicitudExiste)
            {
                return BadRequest("Ya existe una solicitud o amistad entre estos usuarios.");
            }

            var amigo = new Amigo
            {
                UsuarioId = request.UsuarioId,
                UsuarioAmigoId = request.UsuarioAmigoId,
                FechaAgregado = DateTime.Now,
                EstadoAmistad = "Pendiente"
            };

            _context.Amigos.Add(amigo);
            await _context.SaveChangesAsync();

            return Ok("Solicitud de amistad enviada correctamente.");
        }

        [HttpPut("{id}/aceptar")]
        public async Task<IActionResult> AceptarSolicitud(int id)
        {
            var amigo = await _context.Amigos.FindAsync(id);

            if (amigo == null)
            {
                return NotFound("Solicitud no encontrada.");
            }

            amigo.EstadoAmistad = "Aceptada";
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarAmistad(int id)
        {
            var amigo = await _context.Amigos.FindAsync(id);

            if (amigo == null)
            {
                return NotFound("Amistad no encontrada.");
            }

            _context.Amigos.Remove(amigo);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
