using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IRecompensaLN
    {
        Respuesta<List<TRecompensa>> Listar();
        Respuesta<TRecompensa> Obtener(int id);
        Respuesta<bool> Agregar(TRecompensa entidad);
        Respuesta<bool> Modificar(TRecompensa entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
