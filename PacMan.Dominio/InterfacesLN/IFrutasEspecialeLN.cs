using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IFrutasEspecialeLN
    {
        Respuesta<List<TFrutasEspeciale>> Listar();
        Respuesta<TFrutasEspeciale> Obtener(int id);
        Respuesta<bool> Agregar(TFrutasEspeciale entidad);
        Respuesta<bool> Modificar(TFrutasEspeciale entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
