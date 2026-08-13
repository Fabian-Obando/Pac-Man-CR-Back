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


        /* =========================================================
           OBTENER TODAS LAS SKINS ACTIVAS
        ========================================================= */

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SkinRespuestaDTO>>> ObtenerSkins()
        {
            var skins = await _context.Skins
                .AsNoTracking()
                .Where(x => x.Activa)
                .OrderBy(x => x.TipoPersonaje)
                .ThenBy(x => x.PrecioOro)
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


        /* =========================================================
           OBTENER UNA SKIN
        ========================================================= */

        [HttpGet("{id:int}")]
        public async Task<ActionResult<SkinRespuestaDTO>> ObtenerSkin(int id)
        {
            var skin = await _context.Skins
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.SkinId == id);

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


        /* =========================================================
           COMPRAR SKIN

           IMPORTANTE:
           El Front NO descuenta oro.

           El backend:
           1. Verifica usuario.
           2. Verifica skin.
           3. Verifica propiedad.
           4. Verifica oro.
           5. Descuenta oro.
           6. Registra la skin.
           7. Registra la transacción.
        ========================================================= */

        [HttpPost("comprar")]
        public async Task<ActionResult<CompraSkinRespuestaDTO>> ComprarSkin(
            ComprarSkinDTO request)
        {
            if (request.UsuarioId <= 0 || request.SkinId <= 0)
            {
                return BadRequest("Los datos enviados no son válidos.");
            }


            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(x =>
                    x.UsuarioId == request.UsuarioId);

            if (usuario == null)
            {
                return NotFound("Usuario no encontrado.");
            }


            var skin = await _context.Skins
                .FirstOrDefaultAsync(x =>
                    x.SkinId == request.SkinId &&
                    x.Activa);

            if (skin == null)
            {
                return NotFound(
                    "Skin no encontrada o no disponible."
                );
            }


            var yaComprada =
                await _context.UsuarioSkins
                    .AnyAsync(x =>
                        x.UsuarioId == request.UsuarioId &&
                        x.SkinId == request.SkinId);

            if (yaComprada)
            {
                return Conflict(
                    "El usuario ya posee esta skin."
                );
            }


            /*
             * Las skins gratuitas también pueden asignarse
             * mediante el sistema de inicialización.
             */
            if (skin.PrecioOro <= 0)
            {
                return BadRequest(
                    "Esta skin es gratuita y debe obtenerse automáticamente."
                );
            }


            if (usuario.OroActual < skin.PrecioOro)
            {
                return BadRequest(
                    "Oro insuficiente para comprar esta skin."
                );
            }


            /*
             * Transacción para evitar que se descuente oro
             * sin registrar correctamente la compra.
             */
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            try
            {
                /* -------------------------------------------------
                   DESCONTAR ORO
                ------------------------------------------------- */

                usuario.OroActual -= skin.PrecioOro;


                /* -------------------------------------------------
                   REGISTRAR SKIN DEL USUARIO
                ------------------------------------------------- */

                _context.UsuarioSkins.Add(
                    new UsuarioSkin
                    {
                        UsuarioId = usuario.UsuarioId,

                        SkinId = skin.SkinId,

                        /*
                         * Comprar no significa equipar.
                         * El usuario decide después.
                         */
                        Equipada = false,

                        FechaObtencion = DateTime.Now
                    }
                );


                /* -------------------------------------------------
                   HISTORIAL DE ORO
                ------------------------------------------------- */

                _context.TransaccionesOros.Add(
                    new TransaccionesOro
                    {
                        UsuarioId = usuario.UsuarioId,

                        Cantidad = -skin.PrecioOro,

                        TipoMovimiento = "Compra Skin",

                        Descripcion =
                            $"Compra de skin: {skin.NombreSkin}",

                        FechaMovimiento = DateTime.Now
                    }
                );


                await _context.SaveChangesAsync();

                await transaction.CommitAsync();


                return Ok(
                    new CompraSkinRespuestaDTO
                    {
                        Mensaje =
                            "Skin comprada correctamente.",

                        UsuarioId =
                            usuario.UsuarioId,

                        SkinId =
                            skin.SkinId,

                        /*
                         * Le devolvemos al Front el saldo REAL.
                         */
                        OroActual =
                            usuario.OroActual
                    }
                );
            }
            catch
            {
                await transaction.RollbackAsync();

                return StatusCode(
                    500,
                    "No fue posible completar la compra."
                );
            }
        }
    }
}