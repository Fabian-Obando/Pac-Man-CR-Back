using System;
using System.Collections.Generic;
using System.Text;

namespace PacMan.Dominio.InterfacesAD
{
        public interface IRepositorioAD<TEntity>
            where TEntity : class
        {
            void Agregar(TEntity entity);

            void Modificar(TEntity entity);

            void Eliminar(TEntity entity);

            TEntity Obtener(int id);

            IEnumerable<TEntity> Listar();
        }
    }