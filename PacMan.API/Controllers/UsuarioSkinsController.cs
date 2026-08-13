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

        public UsuarioSkinsController(
            VentasContext context)
        {
            _context = context;
        }


        /* =========================================================
           LISTAR TODAS
           Útil principalmente para administración.
        ========================================================= */

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UsuarioSkinRespuestaDTO>>> Listar()
        {
            var datos =
                await _context.UsuarioSkins
                    .AsNoTracking()
                    .ToListAsync();

            return Ok(
                datos.Select(ConvertirRespuesta)
            );
        }


        /* =========================================================
           SKINS DE UN USUARIO

           Cada jugador recibe únicamente sus skins.
        ========================================================= */

        [HttpGet("usuario/{usuarioId:int}")]
        public async Task<ActionResult<IEnumerable<UsuarioSkinDetalleDTO>>> ObtenerPorUsuario(
            int usuarioId)
        {
            var existeUsuario =
                await _context.Usuarios
                    .AnyAsync(x =>
                        x.UsuarioId == usuarioId);

            if (!existeUsuario)
            {
                return NotFound(
                    "Usuario no encontrado."
                );
            }


            var skins =
                await _context.UsuarioSkins
                    .AsNoTracking()
                    .Include(x => x.Skin)
                    .Where(x =>
                        x.UsuarioId == usuarioId)
                    .OrderBy(x =>
                        x.Skin.TipoPersonaje)
                    .ThenBy(x =>
                        x.Skin.NombreSkin)
                    .Select(x =>
                        new UsuarioSkinDetalleDTO
                        {
                            UsuarioSkinId =
                                x.UsuarioSkinId,

                            UsuarioId =
                                x.UsuarioId,

                            SkinId =
                                x.SkinId,

                            NombreSkin =
                                x.Skin.NombreSkin,

                            TipoPersonaje =
                                x.Skin.TipoPersonaje,

                            Equipada =
                                x.Equipada,

                            FechaObtencion =
                                x.FechaObtencion
                        }
                    )
                    .ToListAsync();


            return Ok(skins);
        }


        /* =========================================================
           SKINS EQUIPADAS DEL USUARIO

           Debe devolver como máximo:
           - 1 Pac-Man
           - 1 Fantasma
           - 1 Monstruo

           Esto será utilizado posteriormente por Juego.
        ========================================================= */

        [HttpGet("equipadas/{usuarioId:int}")]
        public async Task<ActionResult<IEnumerable<UsuarioSkinDetalleDTO>>> ObtenerEquipadas(
            int usuarioId)
        {
            var skins =
                await _context.UsuarioSkins
                    .AsNoTracking()
                    .Include(x => x.Skin)
                    .Where(x =>
                        x.UsuarioId == usuarioId &&
                        x.Equipada)
                    .Select(x =>
                        new UsuarioSkinDetalleDTO
                        {
                            UsuarioSkinId =
                                x.UsuarioSkinId,

                            UsuarioId =
                                x.UsuarioId,

                            SkinId =
                                x.SkinId,

                            NombreSkin =
                                x.Skin.NombreSkin,

                            TipoPersonaje =
                                x.Skin.TipoPersonaje,

                            Equipada =
                                x.Equipada,

                            FechaObtencion =
                                x.FechaObtencion
                        }
                    )
                    .ToListAsync();


            return Ok(skins);
        }


        /* =========================================================
           INICIALIZAR SKINS GRATUITAS

           Esto soluciona tanto usuarios nuevos como usuarios
           que ya existían antes de crear la tienda.

           Toda skin activa cuyo PrecioOro sea 0 se asigna
           automáticamente al jugador.
        ========================================================= */

        [HttpPost("inicializar/{usuarioId:int}")]
        public async Task<IActionResult> InicializarSkins(
            int usuarioId)
        {
            var usuario =
                await _context.Usuarios
                    .FirstOrDefaultAsync(x =>
                        x.UsuarioId == usuarioId);

            if (usuario == null)
            {
                return NotFound(
                    "Usuario no encontrado."
                );
            }


            /*
             * Obtenemos las skins gratuitas.
             *
             * Debemos tener:
             *
             * Pac-Man clásico = 0
             * Fantasma rojo = 0
             * Demonio = 0
             */
            var gratuitas =
                await _context.Skins
                    .Where(x =>
                        x.Activa &&
                        x.PrecioOro == 0)
                    .ToListAsync();


            foreach (var skin in gratuitas)
            {
                var yaExiste =
                    await _context.UsuarioSkins
                        .AnyAsync(x =>
                            x.UsuarioId == usuarioId &&
                            x.SkinId == skin.SkinId);

                if (yaExiste)
                {
                    continue;
                }


                /*
                 * Revisamos si el usuario ya tiene
                 * una skin equipada de esa categoría.
                 */
                var tieneEquipadaCategoria =
                    await _context.UsuarioSkins
                        .Include(x => x.Skin)
                        .AnyAsync(x =>
                            x.UsuarioId == usuarioId &&
                            x.Equipada &&
                            x.Skin.TipoPersonaje ==
                            skin.TipoPersonaje);


                _context.UsuarioSkins.Add(
                    new UsuarioSkin
                    {
                        UsuarioId =
                            usuarioId,

                        SkinId =
                            skin.SkinId,

                        /*
                         * Si todavía no tiene una equipada
                         * de esta categoría, la gratuita
                         * queda como predeterminada.
                         */
                        Equipada =
                            !tieneEquipadaCategoria,

                        FechaObtencion =
                            DateTime.Now
                    }
                );
            }


            await _context.SaveChangesAsync();


            return Ok(
                new
                {
                    mensaje =
                        "Skins iniciales verificadas correctamente."
                }
            );
        }


        /* =========================================================
           EQUIPAR SKIN

           Una skin equipada POR CATEGORÍA.

           Ejemplo:
           Pac-Man Hielo       ✅
           Fantasma Rojo       ✅
           Monstruo Demonio    ✅

           Las tres pueden estar equipadas simultáneamente.
        ========================================================= */

        [HttpPut("equipar")]
        public async Task<ActionResult<EquiparSkinRespuestaDTO>> Equipar(
            EquiparSkinDTO request)
        {
            if (
                request.UsuarioId <= 0 ||
                request.SkinId <= 0)
            {
                return BadRequest(
                    "Los datos enviados no son válidos."
                );
            }


            var usuarioSkin =
                await _context.UsuarioSkins
                    .Include(x => x.Skin)
                    .FirstOrDefaultAsync(x =>
                        x.UsuarioId == request.UsuarioId &&
                        x.SkinId == request.SkinId);

            if (usuarioSkin == null)
            {
                return BadRequest(
                    "El usuario no posee esta skin."
                );
            }


            if (!usuarioSkin.Skin.Activa)
            {
                return BadRequest(
                    "Esta skin no está disponible."
                );
            }


            var tipoPersonaje =
                usuarioSkin.Skin.TipoPersonaje;


            /*
             * Buscamos todas las skins que el jugador posee
             * de ESTA categoría.
             */
            var skinsMismaCategoria =
                await _context.UsuarioSkins
                    .Include(x => x.Skin)
                    .Where(x =>
                        x.UsuarioId == request.UsuarioId &&
                        x.Skin.TipoPersonaje == tipoPersonaje)
                    .ToListAsync();


            /*
             * Quitamos equipada solamente dentro
             * de esa categoría.
             */
            foreach (var skinUsuario in skinsMismaCategoria)
            {
                skinUsuario.Equipada =
                    skinUsuario.SkinId ==
                    request.SkinId;
            }


            await _context.SaveChangesAsync();


            return Ok(
                new EquiparSkinRespuestaDTO
                {
                    Mensaje =
                        "Skin equipada correctamente.",

                    UsuarioId =
                        request.UsuarioId,

                    SkinId =
                        usuarioSkin.SkinId,

                    NombreSkin =
                        usuarioSkin.Skin.NombreSkin,

                    TipoPersonaje =
                        usuarioSkin.Skin.TipoPersonaje
                }
            );
        }


        /* =========================================================
           BUSCAR REGISTRO
        ========================================================= */

        [HttpGet("{id:int}")]
        public async Task<ActionResult<UsuarioSkinRespuestaDTO>> Buscar(
            int id)
        {
            var entidad =
                await _context.UsuarioSkins
                    .FindAsync(id);

            if (entidad == null)
            {
                return NotFound(
                    "Registro no encontrado."
                );
            }


            return Ok(
                ConvertirRespuesta(entidad)
            );
        }


        /* =========================================================
           CONVERSIÓN
        ========================================================= */

        private static UsuarioSkinRespuestaDTO ConvertirRespuesta(
            UsuarioSkin entidad)
        {
            return new UsuarioSkinRespuestaDTO
            {
                UsuarioSkinId =
                    entidad.UsuarioSkinId,

                UsuarioId =
                    entidad.UsuarioId,

                SkinId =
                    entidad.SkinId,

                Equipada =
                    entidad.Equipada,

                FechaObtencion =
                    entidad.FechaObtencion
            };
        }
    }
}