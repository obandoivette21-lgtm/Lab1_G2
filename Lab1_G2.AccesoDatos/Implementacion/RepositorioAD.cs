using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Lab1_G2.Dominio.InterfazAD;
using Lab1_G2.AccesoDatos.Contexto;

namespace Lab1_G2.AccesoDatos.Implementacion
{
    /// <summary>
    /// Implementación concreta y genérica del repositorio utilizando Entity Framework Core.
    /// </summary>
    public class RepositorioAD<T> : IRepositorioAD<T> where T : class
    {
        private readonly VentasContext _context;
        private readonly DbSet<T> _dbSet;

        public RepositorioAD(VentasContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _dbSet = _context.Set<T>();
        }

        public void Insertar(T clase)
        {
            _dbSet.Add(clase);
        }

        public void Modificar(T clase)
        {
            _dbSet.Attach(clase);
            _context.Entry(clase).State = EntityState.Modified;
        }

        public void Eliminar(T clase)
        {
            if (_context.Entry(clase).State == EntityState.Detached)
            {
                _dbSet.Attach(clase);
            }
            _dbSet.Remove(clase);
        }

        public IEnumerable<T> Obtener(Expression<Func<T, bool>> predicado)
        {
            return _dbSet.Where(predicado).ToList();
        }

        public T? Buscar(params object[] keyValues)
        {
            return _dbSet.Find(keyValues);
        }

        public IEnumerable<T> Listar()
        {
            return _dbSet.ToList();
        }
    }
}

