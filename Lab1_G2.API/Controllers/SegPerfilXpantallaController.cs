using Microsoft.AspNetCore.Mvc;
using Lab1_G2.Dominio.EntidadesTipadas;
using Lab1_G2.Dominio.InterfazLN;
using Lab1_G2.Utilitarios;

namespace Lab1_G2.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SegPerfilXpantallaController : ControllerBase
    {
        private readonly ISegPerfilXpantallaLN _segPerfilXpantallaLN;

        public SegPerfilXpantallaController(ISegPerfilXpantallaLN segPerfilXpantallaLN)
        {
            _segPerfilXpantallaLN = segPerfilXpantallaLN;
        }

        [HttpGet]
        public ActionResult<Respuesta<IEnumerable<TSegPerfilXpantalla>>> Listar()
        {
            var respuesta = _segPerfilXpantallaLN.Listar();
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpGet("{id}")]
        public ActionResult<Respuesta<TSegPerfilXpantalla>> Buscar(int id)
        {
            var respuesta = _segPerfilXpantallaLN.Buscar(new TSegPerfilXpantalla { PerfilXpantallaId = id });
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPost("buscar")]
        public ActionResult<Respuesta<IEnumerable<TSegPerfilXpantalla>>> Obtener([FromBody] TSegPerfilXpantalla filtro)
        {
            var respuesta = _segPerfilXpantallaLN.Obtener(filtro);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPost]
        public ActionResult<Respuesta<TSegPerfilXpantalla>> Insertar([FromBody] TSegPerfilXpantalla perfilXpantalla)
        {
            var respuesta = _segPerfilXpantallaLN.Insertar(perfilXpantalla);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPut]
        public ActionResult<Respuesta<TSegPerfilXpantalla>> Modificar([FromBody] TSegPerfilXpantalla perfilXpantalla)
        {
            var respuesta = _segPerfilXpantallaLN.Modificar(perfilXpantalla);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpDelete("{id}")]
        public ActionResult<Respuesta<bool>> Eliminar(int id)
        {
            var respuesta = _segPerfilXpantallaLN.Eliminar(new TSegPerfilXpantalla { PerfilXpantallaId = id });
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }
    }
}
