using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SkinsController : ControllerBase
    {
        private readonly VentasContext _context;

        public SkinsController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SkinRespuestaDTO>>> ObtenerSkins()
        {
            var skins = await _context.Skins
                .Where(x => x.Activa)
                .Select(skin => new SkinRespuestaDTO
                {
                    SkinId = skin.SkinId,
                    NombreSkin = skin.NombreSkin,
                    Descripcion = skin.Descripcion,
                    TipoPersonaje = skin.TipoPersonaje,
                    PrecioOro = skin.PrecioOro,
                    Activa = skin.Activa
                })
                .ToListAsync();

            return Ok(skins);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SkinRespuestaDTO>> ObtenerSkin(int id)
        {
            var skin = await _context.Skins.FindAsync(id);

            if (skin == null)
            {
                return NotFound("Skin no encontrada.");
            }

            return Ok(new SkinRespuestaDTO
            {
                SkinId = skin.SkinId,
                NombreSkin = skin.NombreSkin,
                Descripcion = skin.Descripcion,
                TipoPersonaje = skin.TipoPersonaje,
                PrecioOro = skin.PrecioOro,
                Activa = skin.Activa
            });
        }

        [HttpPost("comprar")]
        public async Task<IActionResult> ComprarSkin(ComprarSkinDTO request)
        {
            var usuario = await _context.Usuarios.FindAsync(request.UsuarioId);
            if (usuario == null)
            {
                return NotFound("Usuario no encontrado.");
            }

            var skin = await _context.Skins.FindAsync(request.SkinId);
            if (skin == null || !skin.Activa)
            {
                return NotFound("Skin no encontrada o no disponible.");
            }

            var yaComprada = await _context.UsuarioSkins.AnyAsync(x =>
                x.UsuarioId == request.UsuarioId && x.SkinId == request.SkinId);

            if (yaComprada)
            {
                return BadRequest("El usuario ya posee esta skin.");
            }

            if (usuario.OroActual < skin.PrecioOro)
            {
                return BadRequest("Oro insuficiente para comprar esta skin.");
            }

            usuario.OroActual -= skin.PrecioOro;

            _context.UsuarioSkins.Add(new UsuarioSkin
            {
                UsuarioId = request.UsuarioId,
                SkinId = request.SkinId,
                Equipada = false,
                FechaObtencion = DateTime.Now
            });

            _context.TransaccionesOros.Add(new TransaccionesOro
            {
                UsuarioId = request.UsuarioId,
                Cantidad = -skin.PrecioOro,
                TipoMovimiento = "Compra Skin",
                Descripcion = $"Compra de skin: {skin.NombreSkin}",
                FechaMovimiento = DateTime.Now
            });

            await _context.SaveChangesAsync();

            return Ok("Skin comprada correctamente.");
        }
    }
}
