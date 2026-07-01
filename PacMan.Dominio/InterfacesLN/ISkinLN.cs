using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface ISkinLN
    {
        Respuesta<List<TSkin>> Listar();
        Respuesta<TSkin> Obtener(int id);
        Respuesta<bool> Agregar(TSkin entidad);
        Respuesta<bool> Modificar(TSkin entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
