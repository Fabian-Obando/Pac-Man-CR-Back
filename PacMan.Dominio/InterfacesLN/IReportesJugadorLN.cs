using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IReportesJugadorLN
    {
        Respuesta<List<TReportesJugador>> Listar();
        Respuesta<TReportesJugador> Obtener(int id);
        Respuesta<bool> Agregar(TReportesJugador entidad);
        Respuesta<bool> Modificar(TReportesJugador entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
