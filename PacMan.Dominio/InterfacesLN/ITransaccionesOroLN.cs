using PacMan.Dominio.EntidadesTipadas;
using PacMan.Utilitarios;

namespace PacMan.Dominio.InterfacesLN
{
    public interface ITransaccionesOroLN
    {
        Respuesta<List<TTransaccionesOro>> Listar();
        Respuesta<TTransaccionesOro> Obtener(int id);
        Respuesta<bool> Agregar(TTransaccionesOro entidad);
        Respuesta<bool> Modificar(TTransaccionesOro entidad);
        Respuesta<bool> Eliminar(int id);
    }
}
