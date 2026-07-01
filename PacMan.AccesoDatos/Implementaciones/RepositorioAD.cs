using Microsoft.EntityFrameworkCore;
using PacMan.AccesoDatos.Contexto;
using PacMan.Dominio.InterfacesAD;

namespace PacMan.AccesoDatos.Implementaciones
{
    public class RepositorioAD<TEntity> : IRepositorioAD<TEntity>
        where TEntity : class
    {
        protected readonly VentasContext _context;
        protected readonly DbSet<TEntity> _dbSet;

        public RepositorioAD(VentasContext context)
        {
            _context = context;
            _dbSet = context.Set<TEntity>();
        }

        public void Agregar(TEntity entity)
        {
            _dbSet.Add(entity);
        }

        public void Modificar(TEntity entity)
        {
            _dbSet.Update(entity);
        }

        public void Eliminar(TEntity entity)
        {
            _dbSet.Remove(entity);
        }

        public TEntity Obtener(int id)
        {
            return _dbSet.Find(id);
        }

        public IEnumerable<TEntity> Listar()
        {
            return _dbSet.ToList();
        }
    }
}