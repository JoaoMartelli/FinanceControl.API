using FinanceControl.Core.Domain.Enums;

namespace FinanceControl.Core.Domain.Responses
{
    public class TransacaoResponse
    {
        public int TransacaoId { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public decimal Valor { get; set; }
        public TipoEnum Tipo { get; set; }
        public int CategoriaId { get; set; }
        public string CategoriaNome { get; set; } = string.Empty;
        public int PessoaId { get; set; }
        public string PessoaNome { get; set; } = string.Empty;
    }
}
