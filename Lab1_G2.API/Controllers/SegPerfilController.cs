using Microsoft.AspNetCore.Mvc;
using Lab1_G2.Dominio.EntidadesTipadas;
using Lab1_G2.Dominio.InterfazLN;
using Lab1_G2.Utilitarios;

namespace Lab1_G2.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SegPerfilController : ControllerBase
    {
        private readonly ISegPerfilLN _segPerfilLN;

        public SegPerfilController(ISegPerfilLN segPerfilLN)
        {
            _segPerfilLN = segPerfilLN;
        }

        [HttpGet]
        public ActionResult<Respuesta<IEnumerable<TSegPerfil>>> Listar()
        {
            var respuesta = _segPerfilLN.Listar();
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpGet("{id}")]
        public ActionResult<Respuesta<TSegPerfil>> Buscar(int id)
        {
            var respuesta = _segPerfilLN.Buscar(new TSegPerfil { CodigoPerfil = id });
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPost("buscar")]
        public ActionResult<Respuesta<IEnumerable<TSegPerfil>>> Obtener([FromBody] TSegPerfil filtro)
        {
            var respuesta = _segPerfilLN.Obtener(filtro);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPost]
        public ActionResult<Respuesta<TSegPerfil>> Insertar([FromBody] TSegPerfil perfil)
        {
            var respuesta = _segPerfilLN.Insertar(perfil);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPut]
        public ActionResult<Respuesta<TSegPerfil>> Modificar([FromBody] TSegPerfil perfil)
        {
            var respuesta = _segPerfilLN.Modificar(perfil);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpDelete("{id}")]
        public ActionResult<Respuesta<bool>> Eliminar(int id)
        {
            var respuesta = _segPerfilLN.Eliminar(new TSegPerfil { CodigoPerfil = id });
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }
    }
}
