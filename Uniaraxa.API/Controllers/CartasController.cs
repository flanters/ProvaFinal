using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class CartasController : ControllerBase
	{
		private readonly ICartasService _service;

		public CartasController(ICartasService service)
		{
			_service = service;
		}

		[HttpGet]
		public IActionResult Get()
		{
			return Ok(_service.ObterTodos());
		}


		[HttpGet("cartas/{id}")]
		public IActionResult ConsultarCartaPorId(string id)
		{
			return Ok(_service.ConsultarCartaPorId(id));
		}

		[HttpPost]
		public IActionResult Post(Carta carta)
		{
			_service.Adicionar(carta);

			return Created("", carta);
		}



		[HttpDelete("{id}")]
		public IActionResult Delete(int id)
		{
			_service.Excluir(id);

			return NoContent();
		}
	}
}