using Microsoft.AspNetCore.Mvc;
using Lab1_G2.Dominio.EntidadesTipadas;
using Lab1_G2.Dominio.InterfazLN;
using Lab1_G2.Utilitarios;

namespace Lab1_G2.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriaController : ControllerBase
    {
        private readonly ICategoriaLN _categoriaLN;

        public CategoriaController(ICategoriaLN categoriaLN)
        {
            _categoriaLN = categoriaLN;
        }

        [HttpGet]
        public ActionResult<Respuesta<IEnumerable<TCategoria>>> Listar()
        {
            var respuesta = _categoriaLN.Listar();
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpGet("{id}")]
        public ActionResult<Respuesta<TCategoria>> Buscar(int id)
        {
            var respuesta = _categoriaLN.Buscar(new TCategoria { CategoriaId = id });
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPost("buscar")]
        public ActionResult<Respuesta<IEnumerable<TCategoria>>> Obtener([FromBody] TCategoria filtro)
        {
            var respuesta = _categoriaLN.Obtener(filtro);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPost]
        public ActionResult<Respuesta<TCategoria>> Insertar([FromBody] TCategoria categoria)
        {
            var respuesta = _categoriaLN.Insertar(categoria);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpPut]
        public ActionResult<Respuesta<TCategoria>> Modificar([FromBody] TCategoria categoria)
        {
            var respuesta = _categoriaLN.Modificar(categoria);
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }

        [HttpDelete("{id}")]
        public ActionResult<Respuesta<bool>> Eliminar(int id)
        {
            var respuesta = _categoriaLN.Eliminar(new TCategoria { CategoriaId = id });
            if (!respuesta.EsCorrecto)
            {
                return BadRequest(respuesta);
            }
            return Ok(respuesta);
        }
    }
}
