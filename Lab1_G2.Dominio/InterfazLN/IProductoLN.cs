using System.Collections.Generic;
using Lab1_G2.Utilitarios;
using Lab1_G2.Dominio.EntidadesTipadas;

namespace Lab1_G2.Dominio.InterfazLN
{
    public interface IProductoLN
    {
        Respuesta<TProducto> Insertar(TProducto clase);
        Respuesta<TProducto> Modificar(TProducto clase);
        Respuesta<bool> Eliminar(TProducto clase);
        Respuesta<IEnumerable<TProducto>> Obtener(TProducto clase);
        Respuesta<TProducto> Buscar(TProducto clase);
        Respuesta<IEnumerable<TProducto>> Listar();
    }
}
