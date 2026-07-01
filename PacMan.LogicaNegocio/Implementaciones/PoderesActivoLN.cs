using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class PoderesActivoLN : IPoderesActivoLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public PoderesActivoLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TPoderesActivo>> Listar()
        {
            try
            {
                var datos = _context.Set<PoderesActivo>().AsNoTracking().ToList();
                return new Respuesta<List<TPoderesActivo>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TPoderesActivo>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TPoderesActivo>> { Estado = false, Mensaje = ex.Message, Datos = new List<TPoderesActivo>() };
            }
        }

        public Respuesta<TPoderesActivo> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<PoderesActivo>().Find(id);
                if (dato == null) return new Respuesta<TPoderesActivo> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TPoderesActivo> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TPoderesActivo>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TPoderesActivo> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TPoderesActivo entidad)
        {
            try
            {
                var dato = _mapper.Map<PoderesActivo>(entidad);
                _context.Set<PoderesActivo>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TPoderesActivo entidad)
        {
            try
            {
                var dato = _context.Set<PoderesActivo>().Find(entidad.PoderActivoId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<PoderesActivo>(entidad);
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
                var dato = _context.Set<PoderesActivo>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<PoderesActivo>().Remove(dato);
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
