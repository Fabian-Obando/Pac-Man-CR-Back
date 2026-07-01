using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IResultadoPartidumLN
    {
        Respuesta<List<TResultadoPartidum>> Listar();
        Respuesta<TResultadoPartidum> Obtener(int id);
        Respuesta<bool> Agregar(TResultadoPartidum entidad);
        Respuesta<bool> Modificar(TResultadoPartidum entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
