using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class RecompensaLN : IRecompensaLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public RecompensaLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TRecompensa>> Listar()
        {
            try
            {
                var datos = _context.Set<Recompensa>().AsNoTracking().ToList();
                return new Respuesta<List<TRecompensa>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TRecompensa>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TRecompensa>> { Estado = false, Mensaje = ex.Message, Datos = new List<TRecompensa>() };
            }
        }

        public Respuesta<TRecompensa> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<Recompensa>().Find(id);
                if (dato == null) return new Respuesta<TRecompensa> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TRecompensa> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TRecompensa>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TRecompensa> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TRecompensa entidad)
        {
            try
            {
                var dato = _mapper.Map<Recompensa>(entidad);
                _context.Set<Recompensa>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TRecompensa entidad)
        {
            try
            {
                var dato = _context.Set<Recompensa>().Find(entidad.RecompensaId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<Recompensa>(entidad);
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
                var dato = _context.Set<Recompensa>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<Recompensa>().Remove(dato);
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
