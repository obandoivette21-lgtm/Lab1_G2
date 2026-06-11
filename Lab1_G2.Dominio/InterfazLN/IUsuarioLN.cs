using System.Collections.Generic;
using Lab1_G2.Utilitarios;
using Lab1_G2.Dominio.EntidadesTipadas;

namespace Lab1_G2.Dominio.InterfazLN
{
    public interface IUsuarioLN
    {
        Respuesta<TUsuario> Insertar(TUsuario clase);
        Respuesta<TUsuario> Modificar(TUsuario clase);
        Respuesta<bool> Eliminar(TUsuario clase);
        Respuesta<IEnumerable<TUsuario>> Obtener(TUsuario clase);
        Respuesta<TUsuario> Buscar(TUsuario clase);
        Respuesta<IEnumerable<TUsuario>> Listar();
    }
}
