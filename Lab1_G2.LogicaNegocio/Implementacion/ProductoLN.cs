using System;
using System.Collections.Generic;
using AutoMapper;
using Lab1_G2.Dominio.Entidades;
using Lab1_G2.Dominio.EntidadesTipadas;
using Lab1_G2.Dominio.InterfazAD;
using Lab1_G2.Dominio.InterfazLN;
using Lab1_G2.Utilitarios;

namespace Lab1_G2.LogicaNegocio.Implementacion
{
    public class ProductoLN : IProductoLN
    {
        private readonly IUnidadTrabajoEF _unidadTrabajo;
        private readonly IMapper _mapper;

        public ProductoLN(IUnidadTrabajoEF unidadTrabajo, IMapper mapper)
        {
            _unidadTrabajo = unidadTrabajo ?? throw new ArgumentNullException(nameof(unidadTrabajo));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public Respuesta<TProducto> Insertar(TProducto clase)
        {
            try
            {
                var entity = _mapper.Map<Producto>(clase);
                entity.CreadoEn = DateTime.UtcNow;

                var repo = _unidadTrabajo.Repositorio<Producto>();
                repo.Insertar(entity);
                _unidadTrabajo.GuardarCambios();

                var resultDto = _mapper.Map<TProducto>(entity);
                return new Respuesta<TProducto>(resultDto, true, "Producto insertado exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TProducto>(default, false, $"Error al insertar el producto: {ex.Message}");
            }
        }

        public Respuesta<TProducto> Modificar(TProducto clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<Producto>();
                var existing = repo.Buscar(clase.ProductoId!);
                if (existing == null)
                {
                    return new Respuesta<TProducto>(default, false, "Producto no encontrado para modificar.");
                }

                _mapper.Map(clase, existing);
                existing.ActualizadoEn = DateTime.UtcNow;

                repo.Modificar(existing);
                _unidadTrabajo.GuardarCambios();

                var resultDto = _mapper.Map<TProducto>(existing);
                return new Respuesta<TProducto>(resultDto, true, "Producto modificado exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TProducto>(default, false, $"Error al modificar the producto: {ex.Message}");
            }
        }

        public Respuesta<bool> Eliminar(TProducto clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<Producto>();
                var existing = repo.Buscar(clase.ProductoId!);
                if (existing == null)
                {
                    return new Respuesta<bool>(false, false, "Producto no encontrado para eliminar.");
                }

                repo.Eliminar(existing);
                _unidadTrabajo.GuardarCambios();

                return new Respuesta<bool>(true, true, "Producto eliminado exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<bool>(false, false, $"Error al eliminar el producto: {ex.Message}");
            }
        }

        public Respuesta<IEnumerable<TProducto>> Obtener(TProducto clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<Producto>();
                var results = repo.Obtener(p => 
                    (string.IsNullOrEmpty(clase.Nombre) || p.Nombre.Contains(clase.Nombre)) &&
                    (clase.CategoriaId == 0 || p.CategoriaId == clase.CategoriaId)
                );

                var listDto = _mapper.Map<IEnumerable<TProducto>>(results);
                return new Respuesta<IEnumerable<TProducto>>(listDto, true, "Búsqueda de productos finalizada.");
            }
            catch (Exception ex)
            {
                return new Respuesta<IEnumerable<TProducto>>(default, false, $"Error al obtener los productos: {ex.Message}");
            }
        }

        public Respuesta<TProducto> Buscar(TProducto clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<Producto>();
                var existing = repo.Buscar(clase.ProductoId!);
                if (existing == null)
                {
                    return new Respuesta<TProducto>(default, false, "Producto no encontrado.");
                }

                var resultDto = _mapper.Map<TProducto>(existing);
                return new Respuesta<TProducto>(resultDto, true, "Producto encontrado.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TProducto>(default, false, $"Error al buscar el producto: {ex.Message}");
            }
        }

        public Respuesta<IEnumerable<TProducto>> Listar()
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<Producto>();
                var list = repo.Listar();
                var listDto = _mapper.Map<IEnumerable<TProducto>>(list);
                return new Respuesta<IEnumerable<TProducto>>(listDto, true, "Listado de productos obtenido.");
            }
            catch (Exception ex)
            {
                return new Respuesta<IEnumerable<TProducto>>(default, false, $"Error al obtener la lista de productos: {ex.Message}");
            }
        }
    }
}
