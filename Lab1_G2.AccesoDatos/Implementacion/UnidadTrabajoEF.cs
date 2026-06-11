using System;
using System.Collections.Concurrent;
using Lab1_G2.Dominio.InterfazAD;
using Lab1_G2.AccesoDatos.Contexto;

namespace Lab1_G2.AccesoDatos.Implementacion
{
    /// <summary>
    /// Implementación concreta de la unidad de trabajo para gestionar el ciclo de vida del DbContext.
    /// </summary>
    public class UnidadTrabajoEF : IUnidadTrabajoEF
    {
        private readonly VentasContext _context;
        private readonly ConcurrentDictionary<Type, object> _repositorios;
        private bool _disposed;

        public UnidadTrabajoEF(VentasContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _repositorios = new ConcurrentDictionary<Type, object>();
        }

        public IRepositorioAD<T> Repositorio<T>() where T : class
        {
            return (IRepositorioAD<T>)_repositorios.GetOrAdd(typeof(T), _ => new RepositorioAD<T>(_context));
        }

        public int GuardarCambios()
        {
            return _context.SaveChanges();
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _context.Dispose();
                }
                _disposed = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
    }
}

