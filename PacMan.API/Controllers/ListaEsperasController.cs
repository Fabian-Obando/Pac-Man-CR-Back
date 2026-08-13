using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ListaEsperasController : ControllerBase
    {
        private readonly VentasContext _context;


        public ListaEsperasController(
            VentasContext context)
        {
            _context = context;
        }


        /* =========================================================
           LISTAR JUGADORES ESPERANDO
        ========================================================= */

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ListaEsperaRespuestaDTO>>>
            Listar()
        {
            var datos =
                await _context.ListaEsperas
                    .AsNoTracking()
                    .Include(x =>
                        x.Usuario)
                    .Where(x =>
                        x.EstadoEspera ==
                        "Esperando")
                    .OrderBy(x =>
                        x.FechaIngreso)
                    .ToListAsync();


            var respuesta =
                datos.Select(
                    (x, indice) =>
                        new ListaEsperaRespuestaDTO
                        {
                            EsperaId =
                                x.EsperaId,

                            UsuarioId =
                                x.UsuarioId,

                            NombreUsuario =
                                x.Usuario.NombreUsuario,

                            Nivel =
                                x.Usuario.Nivel,

                            FechaIngreso =
                                x.FechaIngreso,

                            EstadoEspera =
                                x.EstadoEspera,

                            Posicion =
                                indice + 1
                        }
                );


            return Ok(respuesta);
        }


        /* =========================================================
           ESTADO DEL USUARIO
        ========================================================= */

        [HttpGet("usuario/{usuarioId:int}")]
        public async Task<ActionResult<ListaEsperaRespuestaDTO>>
            ObtenerUsuario(
                int usuarioId)
        {
            var entidad =
                await _context.ListaEsperas
                    .AsNoTracking()
                    .Include(x =>
                        x.Usuario)
                    .Where(x =>
                        x.UsuarioId == usuarioId &&
                        x.EstadoEspera == "Esperando")
                    .OrderByDescending(x =>
                        x.FechaIngreso)
                    .FirstOrDefaultAsync();


            if (entidad == null)
            {
                return NotFound(
                    "El jugador no está en la lista de espera."
                );
            }


            int posicion =
                await _context.ListaEsperas
                    .CountAsync(x =>
                        x.EstadoEspera ==
                            "Esperando"
                        &&
                        x.FechaIngreso <
                            entidad.FechaIngreso)
                + 1;


            return Ok(
                new ListaEsperaRespuestaDTO
                {
                    EsperaId =
                        entidad.EsperaId,

                    UsuarioId =
                        entidad.UsuarioId,

                    NombreUsuario =
                        entidad.Usuario.NombreUsuario,

                    Nivel =
                        entidad.Usuario.Nivel,

                    FechaIngreso =
                        entidad.FechaIngreso,

                    EstadoEspera =
                        entidad.EstadoEspera,

                    Posicion =
                        posicion
                }
            );
        }


        /* =========================================================
           ENTRAR A LA COLA
        ========================================================= */

        [HttpPost("entrar/{usuarioId:int}")]
        public async Task<ActionResult<ListaEsperaRespuestaDTO>>
            Entrar(
                int usuarioId)
        {
            var usuario =
                await _context.Usuarios
                    .FindAsync(usuarioId);


            if (usuario == null)
            {
                return NotFound(
                    "Usuario no encontrado."
                );
            }


            var existente =
                await _context.ListaEsperas
                    .FirstOrDefaultAsync(x =>
                        x.UsuarioId == usuarioId &&
                        x.EstadoEspera == "Esperando");


            if (existente != null)
            {
                return Conflict(
                    "El usuario ya está en la lista de espera."
                );
            }


            var entidad =
                new ListaEspera
                {
                    UsuarioId =
                        usuarioId,

                    FechaIngreso =
                        DateTime.Now,

                    EstadoEspera =
                        "Esperando"
                };


            _context.ListaEsperas.Add(
                entidad
            );


            await _context.SaveChangesAsync();


            var posicion =
                await _context.ListaEsperas
                    .CountAsync(x =>
                        x.EstadoEspera ==
                        "Esperando");


            return Ok(
                new ListaEsperaRespuestaDTO
                {
                    EsperaId =
                        entidad.EsperaId,

                    UsuarioId =
                        entidad.UsuarioId,

                    NombreUsuario =
                        usuario.NombreUsuario,

                    Nivel =
                        usuario.Nivel,

                    FechaIngreso =
                        entidad.FechaIngreso,

                    EstadoEspera =
                        entidad.EstadoEspera,

                    Posicion =
                        posicion
                }
            );
        }


        /* =========================================================
           SALIR DE LA COLA
        ========================================================= */

        [HttpDelete("usuario/{usuarioId:int}")]
        public async Task<IActionResult> Salir(
            int usuarioId)
        {
            var entidades =
                await _context.ListaEsperas
                    .Where(x =>
                        x.UsuarioId == usuarioId &&
                        x.EstadoEspera ==
                            "Esperando")
                    .ToListAsync();


            if (entidades.Count == 0)
            {
                return NotFound(
                    "El usuario no está en la lista de espera."
                );
            }


            _context.ListaEsperas.RemoveRange(
                entidades
            );


            await _context.SaveChangesAsync();


            return Ok(
                new
                {
                    mensaje =
                        "Saliste de la lista de espera."
                }
            );
        }
    }
}