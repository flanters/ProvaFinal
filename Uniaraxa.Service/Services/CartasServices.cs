using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Application.Services
{
	public class CartasService : ICartasService
	{
		private readonly ICartasRepository _repository;

		public CartasService(ICartasRepository repository)
		{
			_repository = repository;
		}

		public IEnumerable<Carta> ObterTodos()
		{
			return _repository.ObterTodos();
		}

		public Carta ObterPorId(int id)
		{
			return _repository.ObterPorId(id);
		}
		public void Adicionar(Carta carta)
		{
			
			_repository.Adicionar(carta);
		}

		public void Excluir(int id)
		{
			_repository.Excluir(id);
		}
	}
}