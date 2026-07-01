using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.Entidades;
using PacMan.Dominio.EntidadesTipadas;
using PacMan.Dominio.InterfacesLN;
using PacMan.Utilitarios;

namespace PacMan.LogicaNegocio.Implementaciones
{
    public class TransaccionesOroLN : ITransaccionesOroLN
    {
        private readonly VentasContext _context;
        private readonly IMapper _mapper;

        public TransaccionesOroLN(VentasContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public Respuesta<List<TTransaccionesOro>> Listar()
        {
            try
            {
                var datos = _context.Set<TransaccionesOro>().AsNoTracking().ToList();
                return new Respuesta<List<TTransaccionesOro>> { Estado = true, Mensaje = "Datos obtenidos correctamente.", Datos = _mapper.Map<List<TTransaccionesOro>>(datos) };
            }
            catch (Exception ex)
            {
                return new Respuesta<List<TTransaccionesOro>> { Estado = false, Mensaje = ex.Message, Datos = new List<TTransaccionesOro>() };
            }
        }

        public Respuesta<TTransaccionesOro> Obtener(int id)
        {
            try
            {
                var dato = _context.Set<TransaccionesOro>().Find(id);
                if (dato == null) return new Respuesta<TTransaccionesOro> { Estado = false, Mensaje = "Registro no encontrado.", Datos = default };
                return new Respuesta<TTransaccionesOro> { Estado = true, Mensaje = "Registro encontrado.", Datos = _mapper.Map<TTransaccionesOro>(dato) };
            }
            catch (Exception ex)
            {
                return new Respuesta<TTransaccionesOro> { Estado = false, Mensaje = ex.Message, Datos = default };
            }
        }

        public Respuesta<bool> Agregar(TTransaccionesOro entidad)
        {
            try
            {
                var dato = _mapper.Map<TransaccionesOro>(entidad);
                _context.Set<TransaccionesOro>().Add(dato);
                _context.SaveChanges();
                return new Respuesta<bool> { Estado = true, Mensaje = "Registro agregado correctamente.", Datos = true };
            }
            catch (Exception ex)
            {
                return new Respuesta<bool> { Estado = false, Mensaje = ex.Message, Datos = false };
            }
        }

        public Respuesta<bool> Modificar(TTransaccionesOro entidad)
        {
            try
            {
                var dato = _context.Set<TransaccionesOro>().Find(entidad.TransaccionId);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                var actualizado = _mapper.Map<TransaccionesOro>(entidad);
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
                var dato = _context.Set<TransaccionesOro>().Find(id);
                if (dato == null) return new Respuesta<bool> { Estado = false, Mensaje = "Registro no encontrado.", Datos = false };
                _context.Set<TransaccionesOro>().Remove(dato);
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
