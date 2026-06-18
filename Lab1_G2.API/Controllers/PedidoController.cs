using Microsoft.AspNetCore.Mvc;
using Lab1_G2.Dominio.EntidadesTipadas;
using Lab1_G2.Dominio.InterfazLN;
using Lab1_G2.Utilitarios;

namespace Lab1_G2.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidoController : ControllerBase
    {
        private readonly IPedidoLN _pedidoLN;

        public PedidoController(IPedidoLN pedidoLN)
        {
            _pedidoLN = pedidoLN;
        }

        [HttpGet]
        public ActionResult<Respuesta<IEnumerable<TPedido>>> Listar()
        {
            var respuesta = _pedidoLN.Listar();
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpGet("{id}")]
        public ActionResult<Respuesta<TPedido>> Buscar(int id)
        {
            var respuesta = _pedidoLN.Buscar(new TPedido { PedidoId = id });
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPost("buscar")]
        public ActionResult<Respuesta<IEnumerable<TPedido>>> Obtener([FromBody] TPedido filtro)
        {
            var respuesta = _pedidoLN.Obtener(filtro);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPost]
        public ActionResult<Respuesta<TPedido>> Insertar([FromBody] TPedido pedido)
        {
            var respuesta = _pedidoLN.Insertar(pedido);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPut]
        public ActionResult<Respuesta<TPedido>> Modificar([FromBody] TPedido pedido)
        {
            var respuesta = _pedidoLN.Modificar(pedido);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpDelete("{id}")]
        public ActionResult<Respuesta<bool>> Eliminar(int id)
        {
            var respuesta = _pedidoLN.Eliminar(new TPedido { PedidoId = id });
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }
    }
}
