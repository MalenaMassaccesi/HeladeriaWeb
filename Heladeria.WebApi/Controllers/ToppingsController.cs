using Heladeria.Application;
using Heladeria.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Heladeria.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ToppingsController : ControllerBase
    {
        private readonly IApplication<Topping> _toppingApp;
        public ToppingsController(IApplication<Topping> toppingApp)
        {
            _toppingApp = toppingApp;
        }

        [HttpGet]
        [Route("All")]
        public async Task<IActionResult> All()
        {
            return Ok(_toppingApp.GetAll());
        }

        [HttpGet]
        [Route("ById")]
        public async Task<IActionResult> ById(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }

            var topping = _toppingApp.GetById(Id.Value);

            if (topping is null)
            {
                return NotFound();
            }

            return Ok(topping);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Topping topping)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            _toppingApp.Save(topping);
            return Ok(topping.Id);
        }

        [HttpPut]
        public async Task<IActionResult> Editar(int? Id, Topping topping)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var toppingBack = _toppingApp.GetById(Id.Value);

            if (toppingBack is null)
            {
                return NotFound();
            }

            toppingBack.Nombre = topping.Nombre;
            toppingBack.PrecioExtra = topping.PrecioExtra;

            _toppingApp.Save(toppingBack);
            return Ok(toppingBack);
        }

        [HttpDelete]
        public async Task<IActionResult> Borrar(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }

            var toppingBack = _toppingApp.GetById(Id.Value);

            if (toppingBack is null)
            {
                return NotFound();
            }

            _toppingApp.Delete(toppingBack.Id);
            return Ok();
        }
    }
}