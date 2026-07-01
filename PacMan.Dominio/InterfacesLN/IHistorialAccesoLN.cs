using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IHistorialAccesoLN
    {
        Respuesta<List<THistorialAcceso>> Listar();
        Respuesta<THistorialAcceso> Obtener(int id);
        Respuesta<bool> Agregar(THistorialAcceso entidad);
        Respuesta<bool> Modificar(THistorialAcceso entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
