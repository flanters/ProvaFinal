namespace Uniaraxa.Domain.Entities
{
	public class Carta
	{
		public int Id { get; set; }
		public string NomeCrianca { get; set}
		public int Idade { get; set; }
		public string Cidade { get; set; }
        public string PresenteDesejado { get; set; }
        public string Mensagem { get; set; }
    }
}