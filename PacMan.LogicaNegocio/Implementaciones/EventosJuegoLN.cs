using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class EventosJuegoLN : IEventosJuegoLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public EventosJuegoLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TEventosJuego>> Listar()
        {
            try
            {
                var datos = _context.Set<EventosJuego>().AsNoTracking().ToList();
                return new Respuesta<List<TEventosJuego>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TEventosJuego>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TEventosJuego>> { Estado = false, Mensaje = ex.Message, Datos = new List<TEventosJuego>() };
            }
        }

        public Respuesta<TEventosJuego> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<EventosJuego>().Find(id);
                if (dato == null) return new Respuesta<TEventosJuego> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TEventosJuego> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TEventosJuego>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TEventosJuego> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TEventosJuego entidad)
        {
            try
            {
                var dato = _mapper.Map<EventosJuego>(entidad);
                _context.Set<EventosJuego>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TEventosJuego entidad)
        {
            try
            {
                var dato = _context.Set<EventosJuego>().Find(entidad.EventoId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<EventosJuego>(entidad);
                _context.Entry(dato).CurrentValues.SetValues(actualizado);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro modificado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Eliminar(int id)
        {
            try
            {
                var dato = _context.Set<EventosJuego>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<EventosJuego>().Remove(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro eliminado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }
    }
}
