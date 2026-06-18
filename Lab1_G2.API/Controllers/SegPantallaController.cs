using Microsoft.AspNetCore.Mvc;
using Lab1_G2.Dominio.EntidadesTipadas;
using Lab1_G2.Dominio.InterfazLN;
using Lab1_G2.Utilitarios;

namespace Lab1_G2.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SegPantallaController : ControllerBase
    {
        private readonly ISegPantallaLN _segPantallaLN;

        public SegPantallaController(ISegPantallaLN segPantallaLN)
        {
            _segPantallaLN = segPantallaLN;
        }

        [HttpGet]
        public ActionResult<Respuesta<IEnumerable<TSegPantalla>>> Listar()
        {
            var respuesta = _segPantallaLN.Listar();
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpGet("{id}")]
        public ActionResult<Respuesta<TSegPantalla>> Buscar(int id)
        {
            var respuesta = _segPantallaLN.Buscar(new TSegPantalla { CodigoPantalla = id });
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPost("buscar")]
        public ActionResult<Respuesta<IEnumerable<TSegPantalla>>> Obtener([FromBody] TSegPantalla filtro)
        {
            var respuesta = _segPantallaLN.Obtener(filtro);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPost]
        public ActionResult<Respuesta<TSegPantalla>> Insertar([FromBody] TSegPantalla pantalla)
        {
            var respuesta = _segPantallaLN.Insertar(pantalla);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPut]
        public ActionResult<Respuesta<TSegPantalla>> Modificar([FromBody] TSegPantalla pantalla)
        {
            var respuesta = _segPantallaLN.Modificar(pantalla);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpDelete("{id}")]
        public ActionResult<Respuesta<bool>> Eliminar(int id)
        {
            var respuesta = _segPantallaLN.Eliminar(new TSegPantalla { CodigoPantalla = id });
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }
    }
}
