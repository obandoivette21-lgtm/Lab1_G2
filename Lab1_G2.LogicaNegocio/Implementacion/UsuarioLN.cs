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
    public class UsuarioLN : IUsuarioLN
    {
        private readonly IUnidadTrabajoEF _unidadTrabajo;
        private readonly IMapper _mapper;

        public UsuarioLN(IUnidadTrabajoEF unidadTrabajo, IMapper mapper)
        {
            _unidadTrabajo = unidadTrabajo ?? throw new ArgumentNullException(nameof(unidadTrabajo));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public Respuesta<TUsuario> Insertar(TUsuario clase)
        {
            try
            {
                var entity = _mapper.Map<SegUsuario>(clase);
                entity.FechaActualizacion = DateTime.UtcNow;

                var repo = _unidadTrabajo.Repositorio<SegUsuario>();
                repo.Insertar(entity);
                _unidadTrabajo.GuardarCambios();

                var resultDto = _mapper.Map<TUsuario>(entity);
                return new Respuesta<TUsuario>(resultDto, true, "Usuario insertado exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TUsuario>(default, false, $"Error al insertar el usuario: {ex.Message}");
            }
        }

        public Respuesta<TUsuario> Modificar(TUsuario clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<SegUsuario>();
                var existing = repo.Buscar(clase.Usuario!);
                if (existing == null)
                {
                    return new Respuesta<TUsuario>(default, false, "Usuario no encontrado para modificar.");
                }

                _mapper.Map(clase, existing);
                existing.FechaActualizacion = DateTime.UtcNow;

                repo.Modificar(existing);
                _unidadTrabajo.GuardarCambios();

                var resultDto = _mapper.Map<TUsuario>(existing);
                return new Respuesta<TUsuario>(resultDto, true, "Usuario modificado exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TUsuario>(default, false, $"Error al modificar el usuario: {ex.Message}");
            }
        }

        public Respuesta<bool> Eliminar(TUsuario clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<SegUsuario>();
                var existing = repo.Buscar(clase.Usuario!);
                if (existing == null)
                {
                    return new Respuesta<bool>(false, false, "Usuario no encontrado para eliminar.");
                }

                repo.Eliminar(existing);
                _unidadTrabajo.GuardarCambios();

                return new Respuesta<bool>(true, true, "Usuario de seguridad eliminado exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<bool>(false, false, $"Error al eliminar el usuario: {ex.Message}");
            }
        }

        public Respuesta<IEnumerable<TUsuario>> Obtener(TUsuario clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<SegUsuario>();
                var results = repo.Obtener(u => 
                    (string.IsNullOrEmpty(clase.Usuario) || u.Usuario.Contains(clase.Usuario)) &&
                    (string.IsNullOrEmpty(clase.Nombre) || u.Nombre.Contains(clase.Nombre))
                );

                var listDto = _mapper.Map<IEnumerable<TUsuario>>(results);
                return new Respuesta<IEnumerable<TUsuario>>(listDto, true, "Búsqueda de usuarios finalizada.");
            }
            catch (Exception ex)
            {
                return new Respuesta<IEnumerable<TUsuario>>(default, false, $"Error al obtener los usuarios: {ex.Message}");
            }
        }

        public Respuesta<TUsuario> Buscar(TUsuario clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<SegUsuario>();
                var existing = repo.Buscar(clase.Usuario!);
                if (existing == null)
                {
                    return new Respuesta<TUsuario>(default, false, "Usuario no encontrado.");
                }

                var resultDto = _mapper.Map<TUsuario>(existing);
                return new Respuesta<TUsuario>(resultDto, true, "Usuario encontrado.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TUsuario>(default, false, $"Error al buscar el usuario: {ex.Message}");
            }
        }

        public Respuesta<IEnumerable<TUsuario>> Listar()
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<SegUsuario>();
                var list = repo.Listar();
                var listDto = _mapper.Map<IEnumerable<TUsuario>>(list);
                return new Respuesta<IEnumerable<TUsuario>>(listDto, true, "Listado de usuarios obtenido.");
            }
            catch (Exception ex)
            {
                return new Respuesta<IEnumerable<TUsuario>>(default, false, $"Error al obtener la lista de usuarios: {ex.Message}");
            }
        }
    }
}
