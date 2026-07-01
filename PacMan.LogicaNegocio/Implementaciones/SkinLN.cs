using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class SkinLN : ISkinLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public SkinLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TSkin>> Listar()
        {
            try
            {
                var datos = _context.Set<Skin>().AsNoTracking().ToList();
                return new Respuesta<List<TSkin>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TSkin>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TSkin>> { Estado = false, Mensaje = ex.Message, Datos = new List<TSkin>() };
            }
        }

        public Respuesta<TSkin> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<Skin>().Find(id);
                if (dato == null) return new Respuesta<TSkin> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TSkin> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TSkin>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TSkin> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TSkin entidad)
        {
            try
            {
                var dato = _mapper.Map<Skin>(entidad);
                _context.Set<Skin>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TSkin entidad)
        {
            try
            {
                var dato = _context.Set<Skin>().Find(entidad.SkinId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<Skin>(entidad);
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
                var dato = _context.Set<Skin>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<Skin>().Remove(dato);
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
