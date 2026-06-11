using System.Collections.Generic;
using Lab1_G2.Utilitarios;
using Lab1_G2.Dominio.EntidadesTipadas;

namespace Lab1_G2.Dominio.InterfazLN
{
    public interface ICategoriaLN
    {
        Respuesta<TCategoria> Insertar(TCategoria clase);
        Respuesta<TCategoria> Modificar(TCategoria clase);
        Respuesta<bool> Eliminar(TCategoria clase);
        Respuesta<IEnumerable<TCategoria>> Obtener(TCategoria clase);
        Respuesta<TCategoria> Buscar(TCategoria clase);
        Respuesta<IEnumerable<TCategoria>> Listar();
    }
}
