using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IPartidaLN
    {
        Respuesta<List<TPartida>> Listar();
        Respuesta<TPartida> Obtener(int id);
        Respuesta<bool> Agregar(TPartida entidad);
        Respuesta<bool> Modificar(TPartida entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
