using System.Collections.Generic;
using Lab1_G2.Utilitarios;
using Lab1_G2.Dominio.EntidadesTipadas;

namespace Lab1_G2.Dominio.InterfazLN
{
    public interface IPedidoLN
    {
        Respuesta<TPedido> Insertar(TPedido clase);
        Respuesta<TPedido> Modificar(TPedido clase);
        Respuesta<bool> Eliminar(TPedido clase);
        Respuesta<IEnumerable<TPedido>> Obtener(TPedido clase);
        Respuesta<TPedido> Buscar(TPedido clase);
        Respuesta<IEnumerable<TPedido>> Listar();
    }
}
