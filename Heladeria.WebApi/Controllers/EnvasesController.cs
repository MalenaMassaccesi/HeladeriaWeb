using Heladeria.Application;
using Heladeria.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Heladeria.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnvasesController : ControllerBase
    {
        private readonly IApplication<Envase> _envaseApp;
        public EnvasesController(IApplication<Envase> envaseApp)
        {
            _envaseApp = envaseApp;
        }

        [HttpGet]
        [Route("All")]
        public async Task<IActionResult> All()
        {
            return Ok(_envaseApp.GetAll());
        }

        [HttpGet]
        [Route("ById")]
        public async Task<IActionResult> ById(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }
            var envase = _envaseApp.GetById(Id.Value);

            if (envase is null)
            {
                return NotFound();
            }

            return Ok(envase);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Envase envase)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            _envaseApp.Save(envase);
            return Ok(envase.Id);
        }

        [HttpPut]
        public async Task<IActionResult> Editar(int? Id, Envase envase)
        {
            if (!Id.HasValue || !ModelState.IsValid)
            {
                return BadRequest();
            }

            var envaseBack = _envaseApp.GetById(Id.Value);

            if (envaseBack is null)
            {
                return NotFound();
            }

            envaseBack.Descripcion = envase.Descripcion;
            envaseBack.Precio = envase.Precio;

            _envaseApp.Save(envaseBack);
            return Ok(envaseBack);
        }

        [HttpDelete]
        public async Task<IActionResult> Borrar(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }

            var envaseBack = _envaseApp.GetById(Id.Value);

            if (envaseBack is null)
            {
                return NotFound();
            }

            _envaseApp.Delete(envaseBack.Id);
            return Ok();
        }
    }
}