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
    public class ClienteLN : IClienteLN
    {
        private readonly IUnidadTrabajoEF _unidadTrabajo;
        private readonly IMapper _mapper;

        public ClienteLN(IUnidadTrabajoEF unidadTrabajo, IMapper mapper)
        {
            _unidadTrabajo = unidadTrabajo ?? throw new ArgumentNullException(nameof(unidadTrabajo));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public Respuesta<TCliente> Insertar(TCliente clase)
        {
            try
            {
                var entity = _mapper.Map<Cliente>(clase);
                entity.FechaRegistro = DateTime.UtcNow;
                entity.CreadoEn = DateTime.UtcNow;

                var repo = _unidadTrabajo.Repositorio<Cliente>();
                repo.Insertar(entity);
                _unidadTrabajo.GuardarCambios();

                var resultDto = _mapper.Map<TCliente>(entity);
                return new Respuesta<TCliente>(resultDto, true, "Cliente insertado exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TCliente>(default, false, $"Error al insertar el cliente: {ex.Message}");
            }
        }

        public Respuesta<TCliente> Modificar(TCliente clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<Cliente>();
                var existing = repo.Buscar(clase.ClienteId);
                if (existing == null)
                {
                    return new Respuesta<TCliente>(default, false, "Cliente no encontrado para modificar.");
                }

                _mapper.Map(clase, existing);
                existing.ActualizadoEn = DateTime.UtcNow;

                repo.Modificar(existing);
                _unidadTrabajo.GuardarCambios();

                var resultDto = _mapper.Map<TCliente>(existing);
                return new Respuesta<TCliente>(resultDto, true, "Cliente modificado exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TCliente>(default, false, $"Error al modificar el cliente: {ex.Message}");
            }
        }

        public Respuesta<bool> Eliminar(TCliente clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<Cliente>();
                var existing = repo.Buscar(clase.ClienteId);
                if (existing == null)
                {
                    return new Respuesta<bool>(false, false, "Cliente no encontrado para eliminar.");
                }

                repo.Eliminar(existing);
                _unidadTrabajo.GuardarCambios();

                return new Respuesta<bool>(true, true, "Cliente eliminado exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<bool>(false, false, $"Error al eliminar el cliente: {ex.Message}");
            }
        }

        public Respuesta<IEnumerable<TCliente>> Obtener(TCliente clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<Cliente>();
                var results = repo.Obtener(c => 
                    (string.IsNullOrEmpty(clase.Nombre) || c.Nombre.Contains(clase.Nombre)) &&
                    (string.IsNullOrEmpty(clase.Email) || (c.Email != null && c.Email.Contains(clase.Email)))
                );

                var listDto = _mapper.Map<IEnumerable<TCliente>>(results);
                return new Respuesta<IEnumerable<TCliente>>(listDto, true, "Búsqueda finalizada.");
            }
            catch (Exception ex)
            {
                return new Respuesta<IEnumerable<TCliente>>(default, false, $"Error al obtener los clientes: {ex.Message}");
            }
        }

        public Respuesta<TCliente> Buscar(TCliente clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<Cliente>();
                var existing = repo.Buscar(clase.ClienteId);
                if (existing == null)
                {
                    return new Respuesta<TCliente>(default, false, "Cliente no encontrado.");
                }

                var resultDto = _mapper.Map<TCliente>(existing);
                return new Respuesta<TCliente>(resultDto, true, "Cliente encontrado.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TCliente>(default, false, $"Error al buscar el cliente: {ex.Message}");
            }
        }

        public Respuesta<IEnumerable<TCliente>> Listar()
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<Cliente>();
                var list = repo.Listar();
                var listDto = _mapper.Map<IEnumerable<TCliente>>(list);
                return new Respuesta<IEnumerable<TCliente>>(listDto, true, "Listado de clientes obtenido.");
            }
            catch (Exception ex)
            {
                return new Respuesta<IEnumerable<TCliente>>(default, false, $"Error al obtener la lista de clientes: {ex.Message}");
            }
        }
    }
}
