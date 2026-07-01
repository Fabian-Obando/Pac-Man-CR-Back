using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface INotificacioneLN
    {
        Respuesta<List<TNotificacione>> Listar();
        Respuesta<TNotificacione> Obtener(int id);
        Respuesta<bool> Agregar(TNotificacione entidad);
        Respuesta<bool> Modificar(TNotificacione entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
