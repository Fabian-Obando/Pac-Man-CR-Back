using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class MapaLN : IMapaLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public MapaLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TMapa>> Listar()
        {
            try
            {
                var datos = _context.Set<Mapa>().AsNoTracking().ToList();
                return new Respuesta<List<TMapa>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TMapa>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TMapa>> { Estado = false, Mensaje = ex.Message, Datos = new List<TMapa>() };
            }
        }

        public Respuesta<TMapa> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<Mapa>().Find(id);
                if (dato == null) return new Respuesta<TMapa> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TMapa> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TMapa>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TMapa> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TMapa entidad)
        {
            try
            {
                var dato = _mapper.Map<Mapa>(entidad);
                _context.Set<Mapa>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TMapa entidad)
        {
            try
            {
                var dato = _context.Set<Mapa>().Find(entidad.MapaId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<Mapa>(entidad);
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
                var dato = _context.Set<Mapa>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<Mapa>().Remove(dato);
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
