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
    public class CategoriaLN : ICategoriaLN
    {
        private readonly IUnidadTrabajoEF _unidadTrabajo;
        private readonly IMapper _mapper;

        public CategoriaLN(IUnidadTrabajoEF unidadTrabajo, IMapper mapper)
        {
            _unidadTrabajo = unidadTrabajo ?? throw new ArgumentNullException(nameof(unidadTrabajo));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public Respuesta<TCategoria> Insertar(TCategoria clase)
        {
            try
            {
                var entity = _mapper.Map<Categorium>(clase);
                entity.CreadoEn = DateTime.UtcNow;

                var repo = _unidadTrabajo.Repositorio<Categorium>();
                repo.Insertar(entity);
                _unidadTrabajo.GuardarCambios();

                var resultDto = _mapper.Map<TCategoria>(entity);
                return new Respuesta<TCategoria>(resultDto, true, "Categoría insertada exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TCategoria>(default, false, $"Error al insertar la categoría: {ex.Message}");
            }
        }

        public Respuesta<TCategoria> Modificar(TCategoria clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<Categorium>();
                var existing = repo.Buscar(clase.CategoriaId);
                if (existing == null)
                {
                    return new Respuesta<TCategoria>(default, false, "Categoría no encontrada para modificar.");
                }

                _mapper.Map(clase, existing);
                existing.ActualizadoEn = DateTime.UtcNow;

                repo.Modificar(existing);
                _unidadTrabajo.GuardarCambios();

                var resultDto = _mapper.Map<TCategoria>(existing);
                return new Respuesta<TCategoria>(resultDto, true, "Categoría modificada exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TCategoria>(default, false, $"Error al modificar la categoría: {ex.Message}");
            }
        }

        public Respuesta<bool> Eliminar(TCategoria clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<Categorium>();
                var existing = repo.Buscar(clase.CategoriaId);
                if (existing == null)
                {
                    return new Respuesta<bool>(false, false, "Categoría no encontrada para eliminar.");
                }

                repo.Eliminar(existing);
                _unidadTrabajo.GuardarCambios();

                return new Respuesta<bool>(true, true, "Categoría eliminada exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<bool>(false, false, $"Error al eliminar la categoría: {ex.Message}");
            }
        }

        public Respuesta<IEnumerable<TCategoria>> Obtener(TCategoria clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<Categorium>();
                var results = repo.Obtener(c => 
                    (string.IsNullOrEmpty(clase.NombreCategoria) || c.NombreCategoria.Contains(clase.NombreCategoria))
                );

                var listDto = _mapper.Map<IEnumerable<TCategoria>>(results);
                return new Respuesta<IEnumerable<TCategoria>>(listDto, true, "Búsqueda de categorías finalizada.");
            }
            catch (Exception ex)
            {
                return new Respuesta<IEnumerable<TCategoria>>(default, false, $"Error al obtener las categorías: {ex.Message}");
            }
        }

        public Respuesta<TCategoria> Buscar(TCategoria clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<Categorium>();
                var existing = repo.Buscar(clase.CategoriaId);
                if (existing == null)
                {
                    return new Respuesta<TCategoria>(default, false, "Categoría no encontrada.");
                }

                var resultDto = _mapper.Map<TCategoria>(existing);
                return new Respuesta<TCategoria>(resultDto, true, "Categoría encontrada.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TCategoria>(default, false, $"Error al buscar la categoría: {ex.Message}");
            }
        }

        public Respuesta<IEnumerable<TCategoria>> Listar()
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<Categorium>();
                var list = repo.Listar();
                var listDto = _mapper.Map<IEnumerable<TCategoria>>(list);
                return new Respuesta<IEnumerable<TCategoria>>(listDto, true, "Listado de categorías obtenido.");
            }
            catch (Exception ex)
            {
                return new Respuesta<IEnumerable<TCategoria>>(default, false, $"Error al obtener la lista de categorías: {ex.Message}");
            }
        }
    }
}
