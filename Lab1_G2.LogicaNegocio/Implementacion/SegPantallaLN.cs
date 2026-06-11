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
    public class SegPantallaLN : ISegPantallaLN
    {
        private readonly IUnidadTrabajoEF _unidadTrabajo;
        private readonly IMapper _mapper;

        public SegPantallaLN(IUnidadTrabajoEF unidadTrabajo, IMapper mapper)
        {
            _unidadTrabajo = unidadTrabajo ?? throw new ArgumentNullException(nameof(unidadTrabajo));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public Respuesta<TSegPantalla> Insertar(TSegPantalla clase)
        {
            try
            {
                var entity = _mapper.Map<SegPantalla>(clase);

                var repo = _unidadTrabajo.Repositorio<SegPantalla>();
                repo.Insertar(entity);
                _unidadTrabajo.GuardarCambios();

                var resultDto = _mapper.Map<TSegPantalla>(entity);
                return new Respuesta<TSegPantalla>(resultDto, true, "Pantalla insertada exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TSegPantalla>(default, false, $"Error al insertar la pantalla: {ex.Message}");
            }
        }

        public Respuesta<TSegPantalla> Modificar(TSegPantalla clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<SegPantalla>();
                var existing = repo.Buscar(clase.CodigoPantalla);
                if (existing == null)
                {
                    return new Respuesta<TSegPantalla>(default, false, "Pantalla no encontrada para modificar.");
                }

                _mapper.Map(clase, existing);

                repo.Modificar(existing);
                _unidadTrabajo.GuardarCambios();

                var resultDto = _mapper.Map<TSegPantalla>(existing);
                return new Respuesta<TSegPantalla>(resultDto, true, "Pantalla modificada exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TSegPantalla>(default, false, $"Error al modificar la pantalla: {ex.Message}");
            }
        }

        public Respuesta<bool> Eliminar(TSegPantalla clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<SegPantalla>();
                var existing = repo.Buscar(clase.CodigoPantalla);
                if (existing == null)
                {
                    return new Respuesta<bool>(false, false, "Pantalla no encontrada para eliminar.");
                }

                repo.Eliminar(existing);
                _unidadTrabajo.GuardarCambios();

                return new Respuesta<bool>(true, true, "Pantalla de seguridad eliminada exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<bool>(false, false, $"Error al eliminar la pantalla: {ex.Message}");
            }
        }

        public Respuesta<IEnumerable<TSegPantalla>> Obtener(TSegPantalla clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<SegPantalla>();
                var results = repo.Obtener(p => 
                    (string.IsNullOrEmpty(clase.NombrePantalla) || p.NombrePantalla.Contains(clase.NombrePantalla))
                );

                var listDto = _mapper.Map<IEnumerable<TSegPantalla>>(results);
                return new Respuesta<IEnumerable<TSegPantalla>>(listDto, true, "Búsqueda de pantallas finalizada.");
            }
            catch (Exception ex)
            {
                return new Respuesta<IEnumerable<TSegPantalla>>(default, false, $"Error al obtener las pantallas: {ex.Message}");
            }
        }

        public Respuesta<TSegPantalla> Buscar(TSegPantalla clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<SegPantalla>();
                var existing = repo.Buscar(clase.CodigoPantalla);
                if (existing == null)
                {
                    return new Respuesta<TSegPantalla>(default, false, "Pantalla no encontrada.");
                }

                var resultDto = _mapper.Map<TSegPantalla>(existing);
                return new Respuesta<TSegPantalla>(resultDto, true, "Pantalla encontrada.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TSegPantalla>(default, false, $"Error al buscar la pantalla: {ex.Message}");
            }
        }

        public Respuesta<IEnumerable<TSegPantalla>> Listar()
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<SegPantalla>();
                var list = repo.Listar();
                var listDto = _mapper.Map<IEnumerable<TSegPantalla>>(list);
                return new Respuesta<IEnumerable<TSegPantalla>>(listDto, true, "Listado de pantallas obtenido.");
            }
            catch (Exception ex)
            {
                return new Respuesta<IEnumerable<TSegPantalla>>(default, false, $"Error al obtener la lista de pantallas: {ex.Message}");
            }
        }
    }
}
