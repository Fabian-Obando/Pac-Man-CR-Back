using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class EstadisticasJugadorLN : IEstadisticasJugadorLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public EstadisticasJugadorLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TEstadisticasJugador>> Listar()
        {
            try
            {
                var datos = _context.Set<EstadisticasJugador>().AsNoTracking().ToList();
                return new Respuesta<List<TEstadisticasJugador>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TEstadisticasJugador>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TEstadisticasJugador>> { Estado = false, Mensaje = ex.Message, Datos = new List<TEstadisticasJugador>() };
            }
        }

        public Respuesta<TEstadisticasJugador> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<EstadisticasJugador>().Find(id);
                if (dato == null) return new Respuesta<TEstadisticasJugador> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TEstadisticasJugador> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TEstadisticasJugador>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TEstadisticasJugador> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TEstadisticasJugador entidad)
        {
            try
            {
                var dato = _mapper.Map<EstadisticasJugador>(entidad);
                _context.Set<EstadisticasJugador>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TEstadisticasJugador entidad)
        {
            try
            {
                var dato = _context.Set<EstadisticasJugador>().Find(entidad.EstadisticaId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<EstadisticasJugador>(entidad);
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
                var dato = _context.Set<EstadisticasJugador>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<EstadisticasJugador>().Remove(dato);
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
