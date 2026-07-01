using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class DificultadeLN : IDificultadeLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public DificultadeLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TDificultade>> Listar()
        {
            try
            {
                var datos = _context.Set<Dificultade>().AsNoTracking().ToList();
                return new Respuesta<List<TDificultade>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TDificultade>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TDificultade>> { Estado = false, Mensaje = ex.Message, Datos = new List<TDificultade>() };
            }
        }

        public Respuesta<TDificultade> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<Dificultade>().Find(id);
                if (dato == null) return new Respuesta<TDificultade> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TDificultade> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TDificultade>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TDificultade> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TDificultade entidad)
        {
            try
            {
                var dato = _mapper.Map<Dificultade>(entidad);
                _context.Set<Dificultade>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TDificultade entidad)
        {
            try
            {
                var dato = _context.Set<Dificultade>().Find(entidad.DificultadId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<Dificultade>(entidad);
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
                var dato = _context.Set<Dificultade>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<Dificultade>().Remove(dato);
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
