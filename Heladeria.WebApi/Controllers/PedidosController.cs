using Heladeria.Application;
using Heladeria.Entities;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Heladeria.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PedidosController : ControllerBase
    {
        private readonly IApplication<Pedido> _pedidoApp;
        public PedidosController(IApplication<Pedido> pedidoApp)
        {
            _pedidoApp = pedidoApp;
        }

        [HttpGet]
        [Route("All")]
        public async Task<IActionResult> All()
        {
            return Ok(_pedidoApp.GetAll());
        }

        [HttpGet]
        [Route("ById")]
        public async Task<IActionResult> ById(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }

            var pedido = _pedidoApp.GetById(Id.Value);

            if (pedido is null)
            {
                return NotFound();
            }

            return Ok(pedido);
        }

        [HttpPost]
        public async Task<IActionResult> Crear(Pedido pedido)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            _pedidoApp.Save(pedido);
            return Ok(pedido.Id);
        }

        [HttpPut]
        public async Task<IActionResult> Editar(int? Id, Pedido pedido)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var pedidoBack = _pedidoApp.GetById(Id.Value);

            if (pedidoBack is null)
            {
                return NotFound();
            }

            pedidoBack.ClienteId = pedido.ClienteId;
            pedidoBack.MetodoPagoId = pedido.MetodoPagoId;
            pedidoBack.PromocionId = pedido.PromocionId;
            pedidoBack.Total = pedido.Total;
            pedidoBack.Fecha = pedido.Fecha;

            _pedidoApp.Save(pedidoBack);
            return Ok(pedidoBack);
        }

        [HttpDelete]
        public async Task<IActionResult> Borrar(int? Id)
        {
            if (!Id.HasValue)
            {
                return BadRequest();
            }

            var pedidoBack = _pedidoApp.GetById(Id.Value);

            if (pedidoBack is null)
            {
                return NotFound();
            }

            _pedidoApp.Delete(pedidoBack.Id);
            return Ok();
        }
    }
}