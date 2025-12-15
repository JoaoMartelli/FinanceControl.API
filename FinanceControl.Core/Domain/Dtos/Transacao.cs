using FinanceControl.Core.Domain.Enums;

namespace FinanceControl.Core.Domain.Dtos
{
    public class Transacao
    {
        public int TransacaoId { get; set; }
        public string Descricao { get; set; }
        public decimal Valor { get; set; }
        public TipoEnum Tipo { get; set; }
        public int CategoriaId { get; set; }
        public int PessoaId { get; set; }

        public Categoria Categoria { get; set; }
        public Pessoa Pessoa { get; set; }

        public Transacao()
        {
        }

        public Transacao(string descricao, decimal valor, TipoEnum tipo, int categoriaId, int pessoaId)
        {
            Descricao = descricao;
            Valor = valor;
            Tipo = tipo;
            CategoriaId = categoriaId;
            PessoaId = pessoaId;
        }
    }
}
