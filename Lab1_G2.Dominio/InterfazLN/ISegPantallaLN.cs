using System.Collections.Generic;
using Lab1_G2.Utilitarios;
using Lab1_G2.Dominio.EntidadesTipadas;

namespace Lab1_G2.Dominio.InterfazLN
{
    public interface ISegPantallaLN
    {
        Respuesta<TSegPantalla> Insertar(TSegPantalla clase);
        Respuesta<TSegPantalla> Modificar(TSegPantalla clase);
        Respuesta<bool> Eliminar(TSegPantalla clase);
        Respuesta<IEnumerable<TSegPantalla>> Obtener(TSegPantalla clase);
        Respuesta<TSegPantalla> Buscar(TSegPantalla clase);
        Respuesta<IEnumerable<TSegPantalla>> Listar();
    }
}
