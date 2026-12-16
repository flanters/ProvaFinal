using Dapper;
using System.Data;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Infra.Repositories
{
    public class CartasRepository : ICartasRepository
    {
        private readonly IDbConnection _connection;

        public CartasRepository(IDbConnection connection)
        {
            _connection = connection;
        }

        public IEnumerable<Carta> ObterTodos()
        {
            return _connection.Query<Carta>(
                "SELECT * FROM Carta");
        }

        public Carta ConsultarCartaPorId(int id)
        {
            return _connection.QueryFirstOrDefault<Carta>(
                "SELECT * FROM Carta WHERE Id = @id",
                new { Id = id });
        }

        public void Excluir(int id)
        {
            _connection.Execute(
                "DELETE FROM Carta WHERE Id = @Id",
                new { Id = id });
        }
    }
}