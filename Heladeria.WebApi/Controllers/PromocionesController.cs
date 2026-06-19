using Heladeria.Application;
using Heladeria.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Heladeria.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PromocionesController : ControllerBase
    {
        private readonly IApplication<Promocion> _promocionApp;

        public PromocionesController(IApplication<Promocion> promocionApp)
        {
            _promocionApp = promocionApp;
        }

        [HttpGet]
        [Route("All")]
        public async Task<IActionResult> All()
        {
            return Ok(_promocionApp.GetAll());
        }

        [HttpGet]
        [Route("ById")]
        public async Task<IActionResult> ById(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }

            var promocion = _promocionApp.GetById(Id.Value);

            if (promocion is null)
            {
                return NotFound();
            }

            return Ok(promocion);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Promocion promocion)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            _promocionApp.Save(promocion);
            return Ok(promocion.Id);
        }

        [HttpPut]
        public async Task<IActionResult> Editar(int? Id, Promocion promocion)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var promocionBack = _promocionApp.GetById(Id.Value);

            if (promocionBack is null)
            {
                return NotFound();
            }

            promocionBack.Nombre = promocion.Nombre;
            promocionBack.PorcentajeDescuento = promocion.PorcentajeDescuento;
            promocionBack.Activa = promocion.Activa;

            _promocionApp.Save(promocionBack);
            return Ok(promocionBack);
        }

        [HttpDelete]
        public async Task<IActionResult> Borrar(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }

            var promocionBack = _promocionApp.GetById(Id.Value);

            if (promocionBack is null)
            {
                return NotFound();
            }

            _promocionApp.Delete(promocionBack.Id);
            return Ok();
        }
    }
}
