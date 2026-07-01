using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IRankingGlobalLN
    {
        Respuesta<List<TRankingGlobal>> Listar();
        Respuesta<TRankingGlobal> Obtener(int id);
        Respuesta<bool> Agregar(TRankingGlobal entidad);
        Respuesta<bool> Modificar(TRankingGlobal entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
