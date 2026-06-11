using System.Collections.Generic;
using Lab1_G2.Utilitarios;
using Lab1_G2.Dominio.EntidadesTipadas;

namespace Lab1_G2.Dominio.InterfazLN
{
    public interface ISegPerfilLN
    {
        Respuesta<TSegPerfil> Insertar(TSegPerfil clase);
        Respuesta<TSegPerfil> Modificar(TSegPerfil clase);
        Respuesta<bool> Eliminar(TSegPerfil clase);
        Respuesta<IEnumerable<TSegPerfil>> Obtener(TSegPerfil clase);
        Respuesta<TSegPerfil> Buscar(TSegPerfil clase);
        Respuesta<IEnumerable<TSegPerfil>> Listar();
    }
}
