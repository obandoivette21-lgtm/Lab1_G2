using Microsoft.AspNetCore.Mvc;
using Lab1_G2.Dominio.EntidadesTipadas;
using Lab1_G2.Dominio.InterfazLN;
using Lab1_G2.Utilitarios;

namespace Lab1_G2.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteLN _clienteLN;

        public ClienteController(IClienteLN clienteLN)
        {
            _clienteLN = clienteLN;
        }

        [HttpGet]
        public ActionResult<Respuesta<IEnumerable<TCliente>>> Listar()
        {
            var respuesta = _clienteLN.Listar();
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpGet("{id}")]
        public ActionResult<Respuesta<TCliente>> Buscar(int id)
        {
            var respuesta = _clienteLN.Buscar(new TCliente { ClienteId = id });
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPost("buscar")]
        public ActionResult<Respuesta<IEnumerable<TCliente>>> Obtener([FromBody] TCliente filtro)
        {
            var respuesta = _clienteLN.Obtener(filtro);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPost]
        public ActionResult<Respuesta<TCliente>> Insertar([FromBody] TCliente cliente)
        {
            var respuesta = _clienteLN.Insertar(cliente);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPut]
        public ActionResult<Respuesta<TCliente>> Modificar([FromBody] TCliente cliente)
        {
            var respuesta = _clienteLN.Modificar(cliente);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpDelete("{id}")]
        public ActionResult<Respuesta<bool>> Eliminar(int id)
        {
            var respuesta = _clienteLN.Eliminar(new TCliente { ClienteId = id });
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }
    }
}
