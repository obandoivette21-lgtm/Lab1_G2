using Microsoft.AspNetCore.Mvc;
using Lab1_G2.Dominio.EntidadesTipadas;
using Lab1_G2.Dominio.InterfazLN;
using Lab1_G2.Utilitarios;

namespace Lab1_G2.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsuarioController : ControllerBase
    {
        private readonly IUsuarioLN _usuarioLN;

        public UsuarioController(IUsuarioLN usuarioLN)
        {
            _usuarioLN = usuarioLN;
        }

        [HttpGet]
        public ActionResult<Respuesta<IEnumerable<TUsuario>>> Listar()
        {
            var respuesta = _usuarioLN.Listar();
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpGet("{id}")]
        public ActionResult<Respuesta<TUsuario>> Buscar(string id)
        {
            var respuesta = _usuarioLN.Buscar(new TUsuario { Usuario = id });
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPost("buscar")]
        public ActionResult<Respuesta<IEnumerable<TUsuario>>> Obtener([FromBody] TUsuario filtro)
        {
            var respuesta = _usuarioLN.Obtener(filtro);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPost]
        public ActionResult<Respuesta<TUsuario>> Insertar([FromBody] TUsuario usuario)
        {
            var respuesta = _usuarioLN.Insertar(usuario);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPut]
        public ActionResult<Respuesta<TUsuario>> Modificar([FromBody] TUsuario usuario)
        {
            var respuesta = _usuarioLN.Modificar(usuario);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpDelete("{id}")]
        public ActionResult<Respuesta<bool>> Eliminar(string id)
        {
            var respuesta = _usuarioLN.Eliminar(new TUsuario { Usuario = id });
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }
    }
}
