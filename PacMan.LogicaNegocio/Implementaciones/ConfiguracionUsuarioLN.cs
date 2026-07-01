using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class ConfiguracionUsuarioLN : IConfiguracionUsuarioLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public ConfiguracionUsuarioLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TConfiguracionUsuario>> Listar()
        {
            try
            {
                var datos = _context.Set<ConfiguracionUsuario>().AsNoTracking().ToList();
                return new Respuesta<List<TConfiguracionUsuario>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TConfiguracionUsuario>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TConfiguracionUsuario>> { Estado = false, Mensaje = ex.Message, Datos = new List<TConfiguracionUsuario>() };
            }
        }

        public Respuesta<TConfiguracionUsuario> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<ConfiguracionUsuario>().Find(id);
                if (dato == null) return new Respuesta<TConfiguracionUsuario> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TConfiguracionUsuario> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TConfiguracionUsuario>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TConfiguracionUsuario> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TConfiguracionUsuario entidad)
        {
            try
            {
                var dato = _mapper.Map<ConfiguracionUsuario>(entidad);
                _context.Set<ConfiguracionUsuario>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TConfiguracionUsuario entidad)
        {
            try
            {
                var dato = _context.Set<ConfiguracionUsuario>().Find(entidad.ConfiguracionId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<ConfiguracionUsuario>(entidad);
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
                var dato = _context.Set<ConfiguracionUsuario>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<ConfiguracionUsuario>().Remove(dato);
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
