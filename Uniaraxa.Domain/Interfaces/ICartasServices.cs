

using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Domain.Interfaces
{
    public interface ICartasServices
    {
        IEnumerable<ICartasServices> ObterTodos();
        ICartasServices ConsultarCartaPorId(int id);
        void Adicionar(ICartasServices carta);
        void Excluir(int id);
    }
}