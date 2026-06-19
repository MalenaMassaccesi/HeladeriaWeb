using Heladeria.Application;
using Heladeria.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Heladeria.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MetodosPagoController : ControllerBase
    {
        private readonly IApplication<MetodoPago> _metodoPagoApp;

        public MetodosPagoController(IApplication<MetodoPago> metodoPagoApp)
        {
            _metodoPagoApp = metodoPagoApp;
        }

        [HttpGet]
        [Route("All")]
        public async Task<IActionResult> All()
        {
            return Ok(_metodoPagoApp.GetAll());
        }

        [HttpGet]
        [Route("ById")]
        public async Task<IActionResult> ById(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }
            var metodoPago = _metodoPagoApp.GetById(Id.Value);

            if (metodoPago is null) 
            {
                return NotFound();
            } 
            return Ok(metodoPago);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(MetodoPago metodoPago)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            _metodoPagoApp.Save(metodoPago);
            return Ok(metodoPago.Id);
        }

        [HttpPut]
        public async Task<IActionResult> Editar(int? Id, MetodoPago metodoPago)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var metodoPagoBack = _metodoPagoApp.GetById(Id.Value);

            if (metodoPagoBack is null)
            {
                return NotFound();
            }

            metodoPagoBack.Nombre = metodoPago.Nombre;

            _metodoPagoApp.Save(metodoPagoBack);
            return Ok(metodoPagoBack);
        }

        [HttpDelete]
        public async Task<IActionResult> Borrar(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }
            var metodoPagoBack = _metodoPagoApp.GetById(Id.Value);

            if (metodoPagoBack is null)
            {
                return NotFound();
            }

            _metodoPagoApp.Delete(metodoPagoBack.Id);
            return Ok();
        }
    }
}