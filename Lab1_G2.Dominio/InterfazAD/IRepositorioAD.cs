using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Lab1_G2.Dominio.InterfazAD
{
    /// <summary>
    /// Interfaz genérica para operaciones CRUD de acceso a datos (patrón Repository).
    /// </summary>
    public interface IRepositorioAD<T> where T : class
    {
        void Insertar(T clase);
        void Modificar(T clase);
        void Eliminar(T clase);
        IEnumerable<T> Obtener(Expression<Func<T, bool>> predicado);
        T? Buscar(params object[] keyValues);
        IEnumerable<T> Listar();
    }
}
