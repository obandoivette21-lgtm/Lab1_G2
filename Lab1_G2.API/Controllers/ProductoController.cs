using Microsoft.AspNetCore.Mvc;
using Lab1_G2.Dominio.EntidadesTipadas;
using Lab1_G2.Dominio.InterfazLN;
using Lab1_G2.Utilitarios;

namespace Lab1_G2.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {
        private readonly IProductoLN _productoLN;

        public ProductoController(IProductoLN productoLN)
        {
            _productoLN = productoLN;
        }

        [HttpGet]
        public ActionResult<Respuesta<IEnumerable<TProducto>>> Listar()
        {
            var respuesta = _productoLN.Listar();
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpGet("{id}")]
        public ActionResult<Respuesta<TProducto>> Buscar(string id)
        {
            var respuesta = _productoLN.Buscar(new TProducto { ProductoId = id });
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPost("buscar")]
        public ActionResult<Respuesta<IEnumerable<TProducto>>> Obtener([FromBody] TProducto filtro)
        {
            var respuesta = _productoLN.Obtener(filtro);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPost]
        public ActionResult<Respuesta<TProducto>> Insertar([FromBody] TProducto producto)
        {
            var respuesta = _productoLN.Insertar(producto);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPut]
        public ActionResult<Respuesta<TProducto>> Modificar([FromBody] TProducto producto)
        {
            var respuesta = _productoLN.Modificar(producto);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpDelete("{id}")]
        public ActionResult<Respuesta<bool>> Eliminar(string id)
        {
            var respuesta = _productoLN.Eliminar(new TProducto { ProductoId = id });
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }
    }
}
