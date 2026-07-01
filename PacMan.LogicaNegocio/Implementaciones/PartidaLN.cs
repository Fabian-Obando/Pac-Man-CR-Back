using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class PartidaLN : IPartidaLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public PartidaLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TPartida>> Listar()
        {
            try
            {
                var datos = _context.Set<Partida>().AsNoTracking().ToList();
                return new Respuesta<List<TPartida>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TPartida>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TPartida>> { Estado = false, Mensaje = ex.Message, Datos = new List<TPartida>() };
            }
        }

        public Respuesta<TPartida> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<Partida>().Find(id);
                if (dato == null) return new Respuesta<TPartida> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TPartida> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TPartida>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TPartida> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TPartida entidad)
        {
            try
            {
                var dato = _mapper.Map<Partida>(entidad);
                _context.Set<Partida>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TPartida entidad)
        {
            try
            {
                var dato = _context.Set<Partida>().Find(entidad.PartidaId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<Partida>(entidad);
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
                var dato = _context.Set<Partida>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<Partida>().Remove(dato);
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
