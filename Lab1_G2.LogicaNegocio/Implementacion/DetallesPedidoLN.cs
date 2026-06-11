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
    public class DetallesPedidoLN : IDetallesPedidoLN
    {
        private readonly IUnidadTrabajoEF _unidadTrabajo;
        private readonly IMapper _mapper;

        public DetallesPedidoLN(IUnidadTrabajoEF unidadTrabajo, IMapper mapper)
        {
            _unidadTrabajo = unidadTrabajo ?? throw new ArgumentNullException(nameof(unidadTrabajo));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        }

        public Respuesta<TDetallesPedido> Insertar(TDetallesPedido clase)
        {
            try
            {
                var entity = _mapper.Map<DetallesPedido>(clase);

                var repo = _unidadTrabajo.Repositorio<DetallesPedido>();
                repo.Insertar(entity);
                _unidadTrabajo.GuardarCambios();

                var resultDto = _mapper.Map<TDetallesPedido>(entity);
                return new Respuesta<TDetallesPedido>(resultDto, true, "Detalle de pedido insertado exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TDetallesPedido>(default, false, $"Error al insertar el detalle de pedido: {ex.Message}");
            }
        }

        public Respuesta<TDetallesPedido> Modificar(TDetallesPedido clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<DetallesPedido>();
                var existing = repo.Buscar(clase.DetalleId);
                if (existing == null)
                {
                    return new Respuesta<TDetallesPedido>(default, false, "Detalle de pedido no encontrado para modificar.");
                }

                _mapper.Map(clase, existing);

                repo.Modificar(existing);
                _unidadTrabajo.GuardarCambios();

                var resultDto = _mapper.Map<TDetallesPedido>(existing);
                return new Respuesta<TDetallesPedido>(resultDto, true, "Detalle de pedido modificado exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TDetallesPedido>(default, false, $"Error al modificar el detalle de pedido: {ex.Message}");
            }
        }

        public Respuesta<bool> Eliminar(TDetallesPedido clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<DetallesPedido>();
                var existing = repo.Buscar(clase.DetalleId);
                if (existing == null)
                {
                    return new Respuesta<bool>(false, false, "Detalle de pedido no encontrado para eliminar.");
                }

                repo.Eliminar(existing);
                _unidadTrabajo.GuardarCambios();

                return new Respuesta<bool>(true, true, "Detalle de pedido eliminado exitosamente.");
            }
            catch (Exception ex)
            {
                return new Respuesta<bool>(false, false, $"Error al eliminar el detalle de pedido: {ex.Message}");
            }
        }

        public Respuesta<IEnumerable<TDetallesPedido>> Obtener(TDetallesPedido clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<DetallesPedido>();
                var results = repo.Obtener(d => 
                    (clase.PedidoId == 0 || d.PedidoId == clase.PedidoId) &&
                    (string.IsNullOrEmpty(clase.ProductoId) || d.ProductoId == clase.ProductoId)
                );

                var listDto = _mapper.Map<IEnumerable<TDetallesPedido>>(results);
                return new Respuesta<IEnumerable<TDetallesPedido>>(listDto, true, "Búsqueda de detalles de pedido finalizada.");
            }
            catch (Exception ex)
            {
                return new Respuesta<IEnumerable<TDetallesPedido>>(default, false, $"Error al obtener los detalles de pedido: {ex.Message}");
            }
        }

        public Respuesta<TDetallesPedido> Buscar(TDetallesPedido clase)
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<DetallesPedido>();
                var existing = repo.Buscar(clase.DetalleId);
                if (existing == null)
                {
                    return new Respuesta<TDetallesPedido>(default, false, "Detalle de pedido no encontrado.");
                }

                var resultDto = _mapper.Map<TDetallesPedido>(existing);
                return new Respuesta<TDetallesPedido>(resultDto, true, "Detalle de pedido encontrado.");
            }
            catch (Exception ex)
            {
                return new Respuesta<TDetallesPedido>(default, false, $"Error al buscar el detalle de pedido: {ex.Message}");
            }
        }

        public Respuesta<IEnumerable<TDetallesPedido>> Listar()
        {
            try
            {
                var repo = _unidadTrabajo.Repositorio<DetallesPedido>();
                var list = repo.Listar();
                var listDto = _mapper.Map<IEnumerable<TDetallesPedido>>(list);
                return new Respuesta<IEnumerable<TDetallesPedido>>(listDto, true, "Listado de detalles de pedido obtenido.");
            }
            catch (Exception ex)
            {
                return new Respuesta<IEnumerable<TDetallesPedido>>(default, false, $"Error al obtener la lista de detalles de pedido: {ex.Message}");
            }
        }
    }
}
