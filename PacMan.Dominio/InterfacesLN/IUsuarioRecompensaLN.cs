using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IUsuarioRecompensaLN
    {
        Respuesta<List<TUsuarioRecompensa>> Listar();
        Respuesta<TUsuarioRecompensa> Obtener(int id);
        Respuesta<bool> Agregar(TUsuarioRecompensa entidad);
        Respuesta<bool> Modificar(TUsuarioRecompensa entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
