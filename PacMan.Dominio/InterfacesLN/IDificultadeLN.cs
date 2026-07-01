using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IDificultadeLN
    {
        Respuesta<List<TDificultade>> Listar();
        Respuesta<TDificultade> Obtener(int id);
        Respuesta<bool> Agregar(TDificultade entidad);
        Respuesta<bool> Modificar(TDificultade entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
