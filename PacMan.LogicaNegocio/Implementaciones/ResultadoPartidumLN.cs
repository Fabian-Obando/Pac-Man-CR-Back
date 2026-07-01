using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class ResultadoPartidumLN : IResultadoPartidumLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public ResultadoPartidumLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TResultadoPartidum>> Listar()
        {
            try
            {
                var datos = _context.Set<ResultadoPartidum>().AsNoTracking().ToList();
                return new Respuesta<List<TResultadoPartidum>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TResultadoPartidum>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TResultadoPartidum>> { Estado = false, Mensaje = ex.Message, Datos = new List<TResultadoPartidum>() };
            }
        }

        public Respuesta<TResultadoPartidum> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<ResultadoPartidum>().Find(id);
                if (dato == null) return new Respuesta<TResultadoPartidum> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TResultadoPartidum> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TResultadoPartidum>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TResultadoPartidum> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TResultadoPartidum entidad)
        {
            try
            {
                var dato = _mapper.Map<ResultadoPartidum>(entidad);
                _context.Set<ResultadoPartidum>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TResultadoPartidum entidad)
        {
            try
            {
                var dato = _context.Set<ResultadoPartidum>().Find(entidad.ResultadoId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<ResultadoPartidum>(entidad);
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
                var dato = _context.Set<ResultadoPartidum>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<ResultadoPartidum>().Remove(dato);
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
