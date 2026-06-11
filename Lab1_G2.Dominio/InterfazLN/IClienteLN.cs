using System.Collections.Generic;
using Lab1_G2.Utilitarios;
using Lab1_G2.Dominio.EntidadesTipadas;

namespace Lab1_G2.Dominio.InterfazLN
{
    public interface IClienteLN
    {
        Respuesta<TCliente> Insertar(TCliente clase);
        Respuesta<TCliente> Modificar(TCliente clase);
        Respuesta<bool> Eliminar(TCliente clase);
        Respuesta<IEnumerable<TCliente>> Obtener(TCliente clase);
        Respuesta<TCliente> Buscar(TCliente clase);
        Respuesta<IEnumerable<TCliente>> Listar();
    }
}
