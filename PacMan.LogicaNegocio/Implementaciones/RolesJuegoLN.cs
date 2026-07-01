using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class RolesJuegoLN : IRolesJuegoLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public RolesJuegoLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TRolesJuego>> Listar()
        {
            try
            {
                var datos = _context.Set<RolesJuego>().AsNoTracking().ToList();
                return new Respuesta<List<TRolesJuego>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TRolesJuego>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TRolesJuego>> { Estado = false, Mensaje = ex.Message, Datos = new List<TRolesJuego>() };
            }
        }

        public Respuesta<TRolesJuego> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<RolesJuego>().Find(id);
                if (dato == null) return new Respuesta<TRolesJuego> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TRolesJuego> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TRolesJuego>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TRolesJuego> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TRolesJuego entidad)
        {
            try
            {
                var dato = _mapper.Map<RolesJuego>(entidad);
                _context.Set<RolesJuego>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TRolesJuego entidad)
        {
            try
            {
                var dato = _context.Set<RolesJuego>().Find(entidad.RolId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<RolesJuego>(entidad);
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
                var dato = _context.Set<RolesJuego>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<RolesJuego>().Remove(dato);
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
