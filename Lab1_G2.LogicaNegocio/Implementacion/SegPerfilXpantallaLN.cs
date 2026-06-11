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
    public class SegPerfilXpantallaLN : ISegPerfilXpantallaLN
    {
        private readonly IUnidadTrabajoEF _unidadTrabajo;
        private readonly IMapper _mapper;

        public SegPerfilXpantallaLN(IUnidadTrabajoEF unidadTrabajo, IMapper mapper)
        {
            _unidadTrabajo = unidadTrabajo ?? throw new ArgumentNullException(nameof(unidadTrabajo));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public Respuesta<TSegPerfilXpantalla> Insertar(TSegPerfilXpantalla clase)
        {
            try
            {
                var entity = _mapper.Map<SegPerfilXpantalla>(clase);

                var repo = _unidadTrabajo.Repositorio<SegPerfilXpantalla>();
                repo.Insertar(entity);
                _unidadTrabajo.GuardarCambios();

                var resultDto = _mapper.Map<TSegPerfilXpantalla>(entity);
                return new Respuesta<TSegPerfilXpantalla>(resultDto, true, "Relación Perfil por Pantalla insertada exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TSegPerfilXpantalla>(default, false, $"Error al insertar la relación Perfil por Pantalla: {ex.Message}");
            }
        }

        public Respuesta<TSegPerfilXpantalla> Modificar(TSegPerfilXpantalla clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<SegPerfilXpantalla>();
                var existing = repo.Buscar(clase.PerfilXpantallaId);
                if (existing == null)
                {
                    return new Respuesta<TSegPerfilXpantalla>(default, false, "Relación Perfil por Pantalla no encontrada para modificar.");
                }

                _mapper.Map(clase, existing);

                repo.Modificar(existing);
                _unidadTrabajo.GuardarCambios();

                var resultDto = _mapper.Map<TSegPerfilXpantalla>(existing);
                return new Respuesta<TSegPerfilXpantalla>(resultDto, true, "Relación Perfil por Pantalla modificada exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TSegPerfilXpantalla>(default, false, $"Error al modificar la relación Perfil por Pantalla: {ex.Message}");
            }
        }

        public Respuesta<bool> Eliminar(TSegPerfilXpantalla clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<SegPerfilXpantalla>();
                var existing = repo.Buscar(clase.PerfilXpantallaId);
                if (existing == null)
                {
                    return new Respuesta<bool>(false, false, "Relación Perfil por Pantalla no encontrada para eliminar.");
                }

                repo.Eliminar(existing);
                _unidadTrabajo.GuardarCambios();

                return new Respuesta<bool>(true, true, "Relación Perfil por Pantalla eliminada exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<bool>(false, false, $"Error al eliminar la relación Perfil por Pantalla: {ex.Message}");
            }
        }

        public Respuesta<IEnumerable<TSegPerfilXpantalla>> Obtener(TSegPerfilXpantalla clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<SegPerfilXpantalla>();
                var results = repo.Obtener(p => 
                    (clase.CodigoPerfil == 0 || p.CodigoPerfil == clase.CodigoPerfil) &&
                    (clase.CodigoPantalla == 0 || p.CodigoPantalla == clase.CodigoPantalla)
                );

                var listDto = _mapper.Map<IEnumerable<TSegPerfilXpantalla>>(results);
                return new Respuesta<IEnumerable<TSegPerfilXpantalla>>(listDto, true, "Búsqueda de relación Perfil por Pantalla finalizada.");
            }
            catch (Exception ex)
            {
                return new Respuesta<IEnumerable<TSegPerfilXpantalla>>(default, false, $"Error al obtener las relaciones: {ex.Message}");
            }
        }

        public Respuesta<TSegPerfilXpantalla> Buscar(TSegPerfilXpantalla clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<SegPerfilXpantalla>();
                var existing = repo.Buscar(clase.PerfilXpantallaId);
                if (existing == null)
                {
                    return new Respuesta<TSegPerfilXpantalla>(default, false, "Relación Perfil por Pantalla no encontrada.");
                }

                var resultDto = _mapper.Map<TSegPerfilXpantalla>(existing);
                return new Respuesta<TSegPerfilXpantalla>(resultDto, true, "Relación Perfil por Pantalla encontrada.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TSegPerfilXpantalla>(default, false, $"Error al buscar la relación: {ex.Message}");
            }
        }

        public Respuesta<IEnumerable<TSegPerfilXpantalla>> Listar()
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<SegPerfilXpantalla>();
                var list = repo.Listar();
                var listDto = _mapper.Map<IEnumerable<TSegPerfilXpantalla>>(list);
                return new Respuesta<IEnumerable<TSegPerfilXpantalla>>(listDto, true, "Listado de Perfil por Pantalla obtenido.");
            }
            catch (Exception ex)
            {
                return new Respuesta<IEnumerable<TSegPerfilXpantalla>>(default, false, $"Error al obtener la lista: {ex.Message}");
            }
        }
    }
}
