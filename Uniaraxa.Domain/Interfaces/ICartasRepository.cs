using Uniaraxa.Domain.Repositories;

namespace Uniaraxa.Domain.Interfaces
{
    public interface ICartasRepository
    {
        IEnumerable <Carta> ObterTodos();
        Carta ObterPorId(int id);
        void Adicionar(Carta carta);
        void Excluir(int id);


    }
}