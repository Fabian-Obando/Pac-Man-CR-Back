using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.API.DTOs;

namespace PacMan.API.Controllers
{
    /// <summary>
    /// Controlador encargado únicamente de las opciones
    /// de configuración del mapa dentro del Lobby.
    ///
    /// Utiliza la misma ruta base api/Lobby para mantener
    /// todos los endpoints del vestíbulo agrupados.
    /// </summary>
    [Route("api/Lobby")]
    [ApiController]
    public class LobbyMapasController : ControllerBase
    {
        private readonly VentasContext _context;


        public LobbyMapasController(
            VentasContext context
        )
        {
            _context = context;
        }


        // =====================================================
        // PUT
        // api/Lobby/{salaId}/Mapa
        // =====================================================

        /// <summary>
        /// Cambia el mapa de una partida pendiente.
        ///
        /// Reglas:
        /// - La sala debe existir.
        /// - Solo puede hacerlo el creador.
        /// - El mapa debe existir.
        /// - Solo se puede cambiar antes de iniciar.
        /// </summary>
        [HttpPut("{salaId:int}/Mapa")]
        public async Task<IActionResult> CambiarMapa(
            int salaId,
            LobbyCambiarMapaDTO request
        )
        {
            // =================================================
            // VALIDACIÓN DEL REQUEST
            // =================================================

            if (request.UsuarioCreadorId <= 0)
            {
                return BadRequest(
                    "El usuario creador no es válido."
                );
            }


            if (
                request.MapaId < 1 ||
                request.MapaId > 5
            )
            {
                return BadRequest(
                    "El laberinto seleccionado no es válido."
                );
            }


            // =================================================
            // OBTENER SALA
            // =================================================

            var sala =
                await _context.Salas

                    .FirstOrDefaultAsync(
                        x =>
                            x.SalaId == salaId
                    );


            if (sala == null)
            {
                return NotFound(
                    "Sala no encontrada."
                );
            }


            // =================================================
            // SOLO CREADOR
            // =================================================

            if (
                sala.JugadorCreadorId !=
                request.UsuarioCreadorId
            )
            {
                return BadRequest(
                    "Solo el creador puede cambiar el laberinto."
                );
            }


            // =================================================
            // VALIDAR MAPA
            // =================================================

            var mapa =
                await _context.Mapas

                    .AsNoTracking()

                    .FirstOrDefaultAsync(
                        x =>
                            x.MapaId ==
                            request.MapaId
                    );


            if (mapa == null)
            {
                return BadRequest(
                    "El laberinto seleccionado no existe."
                );
            }


            // =================================================
            // PARTIDA PENDIENTE
            // =================================================

            var partida =
                await _context.Partidas

                    .FirstOrDefaultAsync(
                        x =>
                            x.SalaId == salaId
                            &&
                            x.EstadoPartida ==
                            "Pendiente"
                    );


            if (partida == null)
            {
                return BadRequest(
                    "El laberinto ya no puede cambiarse porque la partida comenzó o el Lobby dejó de estar disponible."
                );
            }


            // =================================================
            // MISMO MAPA
            // =================================================

            if (
                partida.MapaId ==
                request.MapaId
            )
            {
                return NoContent();
            }


            // =================================================
            // CAMBIAR MAPA
            // =================================================

            partida.MapaId =
                request.MapaId;


            await _context.SaveChangesAsync();


            // =================================================
            // OK
            // =================================================

            return NoContent();
        }
    }
}