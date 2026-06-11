using System.Collections.Generic;
using Lab1_G2.Utilitarios;
using Lab1_G2.Dominio.EntidadesTipadas;

namespace Lab1_G2.Dominio.InterfazLN
{
    public interface IDetallesPedidoLN
    {
        Respuesta<TDetallesPedido> Insertar(TDetallesPedido clase);
        Respuesta<TDetallesPedido> Modificar(TDetallesPedido clase);
        Respuesta<bool> Eliminar(TDetallesPedido clase);
        Respuesta<IEnumerable<TDetallesPedido>> Obtener(TDetallesPedido clase);
        Respuesta<TDetallesPedido> Buscar(TDetallesPedido clase);
        Respuesta<IEnumerable<TDetallesPedido>> Listar();
    }
}
