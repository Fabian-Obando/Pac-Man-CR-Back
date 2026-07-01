using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class InventarioJugadorLN : IInventarioJugadorLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public InventarioJugadorLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TInventarioJugador>> Listar()
        {
            try
            {
                var datos = _context.Set<InventarioJugador>().AsNoTracking().ToList();
                return new Respuesta<List<TInventarioJugador>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TInventarioJugador>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TInventarioJugador>> { Estado = false, Mensaje = ex.Message, Datos = new List<TInventarioJugador>() };
            }
        }

        public Respuesta<TInventarioJugador> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<InventarioJugador>().Find(id);
                if (dato == null) return new Respuesta<TInventarioJugador> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TInventarioJugador> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TInventarioJugador>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TInventarioJugador> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TInventarioJugador entidad)
        {
            try
            {
                var dato = _mapper.Map<InventarioJugador>(entidad);
                _context.Set<InventarioJugador>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TInventarioJugador entidad)
        {
            try
            {
                var dato = _context.Set<InventarioJugador>().Find(entidad.InventarioId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<InventarioJugador>(entidad);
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
                var dato = _context.Set<InventarioJugador>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<InventarioJugador>().Remove(dato);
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
