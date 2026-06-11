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
    public class PedidoLN : IPedidoLN
    {
        private readonly IUnidadTrabajoEF _unidadTrabajo;
        private readonly IMapper _mapper;

        public PedidoLN(IUnidadTrabajoEF unidadTrabajo, IMapper mapper)
        {
            _unidadTrabajo = unidadTrabajo ?? throw new ArgumentNullException(nameof(unidadTrabajo));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public Respuesta<TPedido> Insertar(TPedido clase)
        {
            try
            {
                var entity = _mapper.Map<Pedido>(clase);
                entity.FechaPedido = DateTime.UtcNow;
                entity.CreadoEn = DateTime.UtcNow;

                var repo = _unidadTrabajo.Repositorio<Pedido>();
                repo.Insertar(entity);
                _unidadTrabajo.GuardarCambios();

                var resultDto = _mapper.Map<TPedido>(entity);
                return new Respuesta<TPedido>(resultDto, true, "Pedido insertado exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TPedido>(default, false, $"Error al insertar el pedido: {ex.Message}");
            }
        }

        public Respuesta<TPedido> Modificar(TPedido clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<Pedido>();
                var existing = repo.Buscar(clase.PedidoId);
                if (existing == null)
                {
                    return new Respuesta<TPedido>(default, false, "Pedido no encontrado para modificar.");
                }

                _mapper.Map(clase, existing);
                existing.ActualizadoEn = DateTime.UtcNow;

                repo.Modificar(existing);
                _unidadTrabajo.GuardarCambios();

                var resultDto = _mapper.Map<TPedido>(existing);
                return new Respuesta<TPedido>(resultDto, true, "Pedido modificado exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TPedido>(default, false, $"Error al modificar el pedido: {ex.Message}");
            }
        }

        public Respuesta<bool> Eliminar(TPedido clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<Pedido>();
                var existing = repo.Buscar(clase.PedidoId);
                if (existing == null)
                {
                    return new Respuesta<bool>(false, false, "Pedido no encontrado para eliminar.");
                }

                repo.Eliminar(existing);
                _unidadTrabajo.GuardarCambios();

                return new Respuesta<bool>(true, true, "Pedido eliminado exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<bool>(false, false, $"Error al eliminar el pedido: {ex.Message}");
            }
        }

        public Respuesta<IEnumerable<TPedido>> Obtener(TPedido clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<Pedido>();
                var results = repo.Obtener(p => 
                    (clase.ClienteId == 0 || p.ClienteId == clase.ClienteId) &&
                    (string.IsNullOrEmpty(clase.Moneda) || p.Moneda.Contains(clase.Moneda))
                );

                var listDto = _mapper.Map<IEnumerable<TPedido>>(results);
                return new Respuesta<IEnumerable<TPedido>>(listDto, true, "Búsqueda de pedidos finalizada.");
            }
            catch (Exception ex)
            {
                return new Respuesta<IEnumerable<TPedido>>(default, false, $"Error al obtener los pedidos: {ex.Message}");
            }
        }

        public Respuesta<TPedido> Buscar(TPedido clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<Pedido>();
                var existing = repo.Buscar(clase.PedidoId);
                if (existing == null)
                {
                    return new Respuesta<TPedido>(default, false, "Pedido no encontrado.");
                }

                var resultDto = _mapper.Map<TPedido>(existing);
                return new Respuesta<TPedido>(resultDto, true, "Pedido encontrado.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TPedido>(default, false, $"Error al buscar el pedido: {ex.Message}");
            }
        }

        public Respuesta<IEnumerable<TPedido>> Listar()
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<Pedido>();
                var list = repo.Listar();
                var listDto = _mapper.Map<IEnumerable<TPedido>>(list);
                return new Respuesta<IEnumerable<TPedido>>(listDto, true, "Listado de pedidos obtenido.");
            }
            catch (Exception ex)
            {
                return new Respuesta<IEnumerable<TPedido>>(default, false, $"Error al obtener la lista de pedidos: {ex.Message}");
            }
        }
    }
}
