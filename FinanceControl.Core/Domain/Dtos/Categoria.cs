using FinanceControl.Core.Domain.Enums;

namespace FinanceControl.Core.Domain.Dtos
{
    public class Categoria
    {
        public int CategoriaId { get; set; }
        public string Descricao { get; set; }
        public FinalidadeEnum Finalidade { get; set; }

        public List<Transacao> Transacoes { get; set; }

        public Categoria()
        {
            Transacoes = new List<Transacao>();
        }

        public Categoria(string descricao, FinalidadeEnum finalidade)
        {
            Descricao = descricao;
            Finalidade = finalidade;

            Transacoes = new List<Transacao>();
        }
    }
}
