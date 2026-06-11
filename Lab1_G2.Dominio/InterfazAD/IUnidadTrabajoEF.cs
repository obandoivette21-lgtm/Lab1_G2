using System;

namespace Lab1_G2.Dominio.InterfazAD
{
    /// <summary>
    /// Interfaz para coordinar transacciones y guardar cambios (patrón Unit of Work).
    /// </summary>
    public interface IUnidadTrabajoEF : IDisposable
    {
        IRepositorioAD<T> Repositorio<T>() where T : class;
        int GuardarCambios();
    }
}
