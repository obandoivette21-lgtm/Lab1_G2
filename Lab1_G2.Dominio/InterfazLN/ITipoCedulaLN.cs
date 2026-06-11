using System.Collections.Generic;
using Lab1_G2.Utilitarios;
using Lab1_G2.Dominio.EntidadesTipadas;

namespace Lab1_G2.Dominio.InterfazLN
{
    public interface ITipoCedulaLN
    {
        Respuesta<TTipoCedula> Insertar(TTipoCedula clase);
        Respuesta<TTipoCedula> Modificar(TTipoCedula clase);
        Respuesta<bool> Eliminar(TTipoCedula clase);
        Respuesta<IEnumerable<TTipoCedula>> Obtener(TTipoCedula clase);
        Respuesta<TTipoCedula> Buscar(TTipoCedula clase);
        Respuesta<IEnumerable<TTipoCedula>> Listar();
    }
}
