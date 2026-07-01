using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class NotificacioneLN : INotificacioneLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public NotificacioneLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TNotificacione>> Listar()
        {
            try
            {
                var datos = _context.Set<Notificacione>().AsNoTracking().ToList();
                return new Respuesta<List<TNotificacione>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TNotificacione>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TNotificacione>> { Estado = false, Mensaje = ex.Message, Datos = new List<TNotificacione>() };
            }
        }

        public Respuesta<TNotificacione> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<Notificacione>().Find(id);
                if (dato == null) return new Respuesta<TNotificacione> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TNotificacione> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TNotificacione>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TNotificacione> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TNotificacione entidad)
        {
            try
            {
                var dato = _mapper.Map<Notificacione>(entidad);
                _context.Set<Notificacione>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TNotificacione entidad)
        {
            try
            {
                var dato = _context.Set<Notificacione>().Find(entidad.NotificacionId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<Notificacione>(entidad);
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
                var dato = _context.Set<Notificacione>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<Notificacione>().Remove(dato);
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
