using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class HistorialFrutaLN : IHistorialFrutaLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public HistorialFrutaLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<THistorialFruta>> Listar()
        {
            try
            {
                var datos = _context.Set<HistorialFruta>().AsNoTracking().ToList();
                return new Respuesta<List<THistorialFruta>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<THistorialFruta>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<THistorialFruta>> { Estado = false, Mensaje = ex.Message, Datos = new List<THistorialFruta>() };
            }
        }

        public Respuesta<THistorialFruta> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<HistorialFruta>().Find(id);
                if (dato == null) return new Respuesta<THistorialFruta> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<THistorialFruta> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<THistorialFruta>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<THistorialFruta> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(THistorialFruta entidad)
        {
            try
            {
                var dato = _mapper.Map<HistorialFruta>(entidad);
                _context.Set<HistorialFruta>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(THistorialFruta entidad)
        {
            try
            {
                var dato = _context.Set<HistorialFruta>().Find(entidad.HistorialFrutaId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<HistorialFruta>(entidad);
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
                var dato = _context.Set<HistorialFruta>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<HistorialFruta>().Remove(dato);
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
