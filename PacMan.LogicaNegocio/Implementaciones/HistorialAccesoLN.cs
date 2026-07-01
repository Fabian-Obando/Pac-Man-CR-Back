using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class HistorialAccesoLN : IHistorialAccesoLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public HistorialAccesoLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<THistorialAcceso>> Listar()
        {
            try
            {
                var datos = _context.Set<HistorialAcceso>().AsNoTracking().ToList();
                return new Respuesta<List<THistorialAcceso>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<THistorialAcceso>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<THistorialAcceso>> { Estado = false, Mensaje = ex.Message, Datos = new List<THistorialAcceso>() };
            }
        }

        public Respuesta<THistorialAcceso> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<HistorialAcceso>().Find(id);
                if (dato == null) return new Respuesta<THistorialAcceso> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<THistorialAcceso> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<THistorialAcceso>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<THistorialAcceso> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(THistorialAcceso entidad)
        {
            try
            {
                var dato = _mapper.Map<HistorialAcceso>(entidad);
                _context.Set<HistorialAcceso>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(THistorialAcceso entidad)
        {
            try
            {
                var dato = _context.Set<HistorialAcceso>().Find(entidad.AccesoId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<HistorialAcceso>(entidad);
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
                var dato = _context.Set<HistorialAcceso>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<HistorialAcceso>().Remove(dato);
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
