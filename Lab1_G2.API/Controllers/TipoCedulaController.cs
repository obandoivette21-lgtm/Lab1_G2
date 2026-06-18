using Microsoft.AspNetCore.Mvc;
using Lab1_G2.Dominio.EntidadesTipadas;
using Lab1_G2.Dominio.InterfazLN;
using Lab1_G2.Utilitarios;

namespace Lab1_G2.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TipoCedulaController : ControllerBase
    {
        private readonly ITipoCedulaLN _tipoCedulaLN;

        public TipoCedulaController(ITipoCedulaLN tipoCedulaLN)
        {
            _tipoCedulaLN = tipoCedulaLN;
        }

        [HttpGet]
        public ActionResult<Respuesta<IEnumerable<TTipoCedula>>> Listar()
        {
            var respuesta = _tipoCedulaLN.Listar();
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpGet("{id}")]
        public ActionResult<Respuesta<TTipoCedula>> Buscar(int id)
        {
            var respuesta = _tipoCedulaLN.Buscar(new TTipoCedula { TipoCedula1 = id });
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPost("buscar")]
        public ActionResult<Respuesta<IEnumerable<TTipoCedula>>> Obtener([FromBody] TTipoCedula filtro)
        {
            var respuesta = _tipoCedulaLN.Obtener(filtro);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPost]
        public ActionResult<Respuesta<TTipoCedula>> Insertar([FromBody] TTipoCedula tipoCedula)
        {
            var respuesta = _tipoCedulaLN.Insertar(tipoCedula);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPut]
        public ActionResult<Respuesta<TTipoCedula>> Modificar([FromBody] TTipoCedula tipoCedula)
        {
            var respuesta = _tipoCedulaLN.Modificar(tipoCedula);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpDelete("{id}")]
        public ActionResult<Respuesta<bool>> Eliminar(int id)
        {
            var respuesta = _tipoCedulaLN.Eliminar(new TTipoCedula { TipoCedula1 = id });
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }
    }
}
