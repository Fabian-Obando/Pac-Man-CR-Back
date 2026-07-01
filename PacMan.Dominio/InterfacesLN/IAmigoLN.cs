using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface IAmigoLN
    {
        Respuesta<List<TAmigo>> Listar();
        Respuesta<TAmigo> Obtener(int id);
        Respuesta<bool> Agregar(TAmigo entidad);
        Respuesta<bool> Modificar(TAmigo entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
