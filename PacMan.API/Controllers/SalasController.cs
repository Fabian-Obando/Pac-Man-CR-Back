using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;
using PacMan.Dominio.Entidades;

namespace PacMan.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalasController : ControllerBase
    {
        private readonly VentasContext _context;

        public SalasController(VentasContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SalaRespuestaDTO>>> ObtenerSalas()
        {
            var salas = await _context.Salas

                .Include(x => x.JugadorCreador)

                .Where(x => x.EstadoSala != "Cerrada")

                .OrderByDescending(x => x.FechaCreacion)

                .Select(sala => new SalaRespuestaDTO
                {
                    SalaId = sala.SalaId,
                    CodigoSala = sala.CodigoSala,
                    JugadorCreadorId = sala.JugadorCreadorId,
                    NombreCreador = sala.JugadorCreador.NombreUsuario,
                    EstadoSala = sala.EstadoSala,
                    JugadoresActuales = sala.JugadoresActuales,
                    MaxJugadores = sala.MaxJugadores,
                    FechaCreacion = sala.FechaCreacion
                })

                .ToListAsync();

            return Ok(salas);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SalaRespuestaDTO>> ObtenerSala(int id)
        {
            var sala = await _context.Salas.FindAsync(id);

            if (sala == null)
            {
                return NotFound("Sala no encontrada.");
            }

            return Ok(ConvertirSala(sala));
        }

        [HttpGet("codigo/{codigo}")]
        public async Task<ActionResult<SalaRespuestaDTO>> ObtenerSalaPorCodigo(string codigo)
        {
            var sala = await _context.Salas.FirstOrDefaultAsync(x => x.CodigoSala == codigo);

            if (sala == null)
            {
                return NotFound("Sala no encontrada.");
            }

            return Ok(ConvertirSala(sala));
        }

        [HttpPost]
        public async Task<ActionResult<SalaRespuestaDTO>> CrearSala(SalaCrearDTO request)
        {
            var usuarioExiste = await _context.Usuarios.AnyAsync(x =>
                x.UsuarioId == request.JugadorCreadorId &&
                x.EstadoCuenta == "Activo");

            if (!usuarioExiste)
            {
                return BadRequest("El jugador creador no existe o no está activo.");
            }

            // Buscar si el usuario ya tiene una sala abierta
            var salaExistente = await _context.Salas
                .Include(s => s.JugadorCreador)
                .FirstOrDefaultAsync(x =>
                    x.JugadorCreadorId == request.JugadorCreadorId &&
                    x.EstadoSala != "Cerrada");

            if (salaExistente != null)
            {
                return Ok(ConvertirSala(salaExistente));
            }

            var sala = new Sala
            {
                CodigoSala = await GenerarCodigoSalaUnico(),
                JugadorCreadorId = request.JugadorCreadorId,
                EstadoSala = "Esperando",
                JugadoresActuales = 1,
                MaxJugadores = 4,
                FechaCreacion = DateTime.Now
            };

            _context.Salas.Add(sala);
            await _context.SaveChangesAsync();

            // Volver a consultar la sala para cargar el creador
            var salaCreada = await _context.Salas
                .Include(s => s.JugadorCreador)
                .FirstAsync(s => s.SalaId == sala.SalaId);

            return Ok(ConvertirSala(salaCreada));
        }

        [HttpPost("{id}/unirse/{usuarioId}")]
        public async Task<IActionResult> UnirseSala(int id, int usuarioId)
        {
            var sala = await _context.Salas.FindAsync(id);
            if (sala == null)
            {
                return NotFound("Sala no encontrada.");
            }

            var usuarioExiste = await _context.Usuarios.AnyAsync(x => x.UsuarioId == usuarioId && x.EstadoCuenta == "Activo");
            if (!usuarioExiste)
            {
                return BadRequest("El usuario no existe o no está activo.");
            }

            if (sala.JugadoresActuales >= sala.MaxJugadores)
            {
                var yaEnEspera = await _context.ListaEsperas.AnyAsync(x => x.UsuarioId == usuarioId && x.EstadoEspera == "Pendiente");
                if (!yaEnEspera)
                {
                    _context.ListaEsperas.Add(new ListaEspera
                    {
                        UsuarioId = usuarioId,
                        FechaIngreso = DateTime.Now,
                        EstadoEspera = "Pendiente"
                    });

                    await _context.SaveChangesAsync();
                }

                return Ok("La sala está llena. El jugador fue enviado a la lista de espera.");
            }

            sala.JugadoresActuales++;

            if (sala.JugadoresActuales == sala.MaxJugadores)
            {
                sala.EstadoSala = "Completa";
            }

            await _context.SaveChangesAsync();

            return Ok("Jugador agregado a la sala correctamente.");
        }

        [HttpPut("{id}/cerrar")]
        public async Task<IActionResult> CerrarSala(int id)
        {
            var sala = await _context.Salas.FindAsync(id);
            if (sala == null)
            {
                return NotFound("Sala no encontrada.");
            }

            sala.EstadoSala = "Cerrada";
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private async Task<string> GenerarCodigoSalaUnico()
        {
            string codigo;
            do
            {
                codigo = GenerarCodigoSala();
            }
            while (await _context.Salas.AnyAsync(x => x.CodigoSala == codigo));

            return codigo;
        }

        private static string GenerarCodigoSala()
        {
            return $"PAC{Random.Shared.Next(1000, 9999)}";
        }

        private static SalaRespuestaDTO ConvertirSala(Sala sala)
        {
            return new SalaRespuestaDTO
            {
                SalaId = sala.SalaId,
                CodigoSala = sala.CodigoSala,
                JugadorCreadorId = sala.JugadorCreadorId,
                NombreCreador = sala.JugadorCreador?.NombreUsuario ?? "",
                EstadoSala = sala.EstadoSala,
                JugadoresActuales = sala.JugadoresActuales,
                MaxJugadores = sala.MaxJugadores,
                FechaCreacion = sala.FechaCreacion
            };
        }
    }
    
}
