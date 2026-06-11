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
    public class SegPerfilLN : ISegPerfilLN
    {
        private readonly IUnidadTrabajoEF _unidadTrabajo;
        private readonly IMapper _mapper;

        public SegPerfilLN(IUnidadTrabajoEF unidadTrabajo, IMapper mapper)
        {
            _unidadTrabajo = unidadTrabajo ?? throw new ArgumentNullException(nameof(unidadTrabajo));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public Respuesta<TSegPerfil> Insertar(TSegPerfil clase)
        {
            try
            {
                var entity = _mapper.Map<SegPerfil>(clase);

                var repo = _unidadTrabajo.Repositorio<SegPerfil>();
                repo.Insertar(entity);
                _unidadTrabajo.GuardarCambios();

                var resultDto = _mapper.Map<TSegPerfil>(entity);
                return new Respuesta<TSegPerfil>(resultDto, true, "Perfil insertado exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TSegPerfil>(default, false, $"Error al insertar el perfil: {ex.Message}");
            }
        }

        public Respuesta<TSegPerfil> Modificar(TSegPerfil clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<SegPerfil>();
                var existing = repo.Buscar(clase.CodigoPerfil);
                if (existing == null)
                {
                    return new Respuesta<TSegPerfil>(default, false, "Perfil no encontrado para modificar.");
                }

                _mapper.Map(clase, existing);

                repo.Modificar(existing);
                _unidadTrabajo.GuardarCambios();

                var resultDto = _mapper.Map<TSegPerfil>(existing);
                return new Respuesta<TSegPerfil>(resultDto, true, "Perfil modificado exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TSegPerfil>(default, false, $"Error al modificar el perfil: {ex.Message}");
            }
        }

        public Respuesta<bool> Eliminar(TSegPerfil clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<SegPerfil>();
                var existing = repo.Buscar(clase.CodigoPerfil);
                if (existing == null)
                {
                    return new Respuesta<bool>(false, false, "Perfil no encontrado para eliminar.");
                }

                repo.Eliminar(existing);
                _unidadTrabajo.GuardarCambios();

                return new Respuesta<bool>(true, true, "Perfil de seguridad eliminado exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<bool>(false, false, $"Error al eliminar el perfil: {ex.Message}");
            }
        }

        public Respuesta<IEnumerable<TSegPerfil>> Obtener(TSegPerfil clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<SegPerfil>();
                var results = repo.Obtener(p => 
                    (string.IsNullOrEmpty(clase.Descripcion) || p.Descripcion.Contains(clase.Descripcion))
                );

                var listDto = _mapper.Map<IEnumerable<TSegPerfil>>(results);
                return new Respuesta<IEnumerable<TSegPerfil>>(listDto, true, "Búsqueda de perfiles finalizada.");
            }
            catch (Exception ex)
            {
                return new Respuesta<IEnumerable<TSegPerfil>>(default, false, $"Error al obtener los perfiles: {ex.Message}");
            }
        }

        public Respuesta<TSegPerfil> Buscar(TSegPerfil clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<SegPerfil>();
                var existing = repo.Buscar(clase.CodigoPerfil);
                if (existing == null)
                {
                    return new Respuesta<TSegPerfil>(default, false, "Perfil no encontrado.");
                }

                var resultDto = _mapper.Map<TSegPerfil>(existing);
                return new Respuesta<TSegPerfil>(resultDto, true, "Perfil encontrado.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TSegPerfil>(default, false, $"Error al buscar el perfil: {ex.Message}");
            }
        }

        public Respuesta<IEnumerable<TSegPerfil>> Listar()
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<SegPerfil>();
                var list = repo.Listar();
                var listDto = _mapper.Map<IEnumerable<TSegPerfil>>(list);
                return new Respuesta<IEnumerable<TSegPerfil>>(listDto, true, "Listado de perfiles obtenido.");
            }
            catch (Exception ex)
            {
                return new Respuesta<IEnumerable<TSegPerfil>>(default, false, $"Error al obtener la lista de perfiles: {ex.Message}");
            }
        }
    }
}
