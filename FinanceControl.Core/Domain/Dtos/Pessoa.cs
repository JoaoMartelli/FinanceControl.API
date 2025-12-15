namespace FinanceControl.Core.Domain.Dtos
{
    public class Pessoa
    {
        public int PessoaId { get; set; }
        public string Nome { get; set; }
        public int Idade { get; set; }

        public List<Transacao> Transacoes { get; set; }

        public Pessoa()
        {
            Transacoes = new List<Transacao>();
        }

        public Pessoa(string nome, int idade)
        {
            Nome = nome;
            Idade = idade;
            Transacoes = new List<Transacao>();
        }
    }
}
