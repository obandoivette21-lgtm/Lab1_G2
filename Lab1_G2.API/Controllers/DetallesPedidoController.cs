using Microsoft.AspNetCore.Mvc;
using Lab1_G2.Dominio.EntidadesTipadas;
using Lab1_G2.Dominio.InterfazLN;
using Lab1_G2.Utilitarios;

namespace Lab1_G2.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DetallesPedidoController : ControllerBase
    {
        private readonly IDetallesPedidoLN _detallesPedidoLN;

        public DetallesPedidoController(IDetallesPedidoLN detallesPedidoLN)
        {
            _detallesPedidoLN = detallesPedidoLN;
        }

        [HttpGet]
        public ActionResult<Respuesta<IEnumerable<TDetallesPedido>>> Listar()
        {
            var respuesta = _detallesPedidoLN.Listar();
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpGet("{id}")]
        public ActionResult<Respuesta<TDetallesPedido>> Buscar(int id)
        {
            var respuesta = _detallesPedidoLN.Buscar(new TDetallesPedido { DetalleId = id });
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPost("buscar")]
        public ActionResult<Respuesta<IEnumerable<TDetallesPedido>>> Obtener([FromBody] TDetallesPedido filtro)
        {
            var respuesta = _detallesPedidoLN.Obtener(filtro);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPost]
        public ActionResult<Respuesta<TDetallesPedido>> Insertar([FromBody] TDetallesPedido detalle)
        {
            var respuesta = _detallesPedidoLN.Insertar(detalle);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPut]
        public ActionResult<Respuesta<TDetallesPedido>> Modificar([FromBody] TDetallesPedido detalle)
        {
            var respuesta = _detallesPedidoLN.Modificar(detalle);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpDelete("{id}")]
        public ActionResult<Respuesta<bool>> Eliminar(int id)
        {
            var respuesta = _detallesPedidoLN.Eliminar(new TDetallesPedido { DetalleId = id });
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }
    }
}
