using Heladeria.Application;
using Heladeria.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Heladeria.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GustosController:ControllerBase
    {
        private readonly IApplication<GustoHelado> _gustoHelado;
        public GustosController(IApplication<GustoHelado> gustoHelado)
        {
            _gustoHelado = gustoHelado;
        }

        [HttpGet]
        [Route("All")]
        public async Task<IActionResult>All()
        { 
            return Ok(_gustoHelado.GetAll());
        }

        [HttpGet]
        [Route("ById")]
        public async Task<IActionResult> ById(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }

            GustoHelado gusto = _gustoHelado.GetById(Id.Value);

            if (gusto is null)
            {
                return NotFound();
            }
            return Ok(gusto);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(GustoHelado gusto)
        {
            if (!ModelState.IsValid)
            { 
                return BadRequest(); 
            }
            _gustoHelado.Save(gusto);
            return Ok(gusto.Id);
        }

        [HttpPut]
        public async Task<IActionResult> Editar(int? Id, GustoHelado gusto)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            GustoHelado gustoBack = _gustoHelado.GetById(Id.Value);

            if (gustoBack is null)
            {
                return NotFound();
            }

            gustoBack.Nombre = gusto.Nombre;
            _gustoHelado.Save(gustoBack);
            return Ok(gustoBack);
        }

        [HttpDelete]
        public async Task<IActionResult> Borrar(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            GustoHelado gustoback = _gustoHelado.GetById(Id.Value);

            if (gustoback is null)
            {
                return NotFound();
            }
            _gustoHelado.Delete(gustoback.Id);
            return Ok();
        }
    }
}
