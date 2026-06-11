using System.Collections.Generic;
using Lab1_G2.Utilitarios;
using Lab1_G2.Dominio.EntidadesTipadas;

namespace Lab1_G2.Dominio.InterfazLN
{
    public interface ISegPerfilXpantallaLN
    {
        Respuesta<TSegPerfilXpantalla> Insertar(TSegPerfilXpantalla clase);
        Respuesta<TSegPerfilXpantalla> Modificar(TSegPerfilXpantalla clase);
        Respuesta<bool> Eliminar(TSegPerfilXpantalla clase);
        Respuesta<IEnumerable<TSegPerfilXpantalla>> Obtener(TSegPerfilXpantalla clase);
        Respuesta<TSegPerfilXpantalla> Buscar(TSegPerfilXpantalla clase);
        Respuesta<IEnumerable<TSegPerfilXpantalla>> Listar();
    }
}
