using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface ILogroLN
    {
        Respuesta<List<TLogro>> Listar();
        Respuesta<TLogro> Obtener(int id);
        Respuesta<bool> Agregar(TLogro entidad);
        Respuesta<bool> Modificar(TLogro entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
