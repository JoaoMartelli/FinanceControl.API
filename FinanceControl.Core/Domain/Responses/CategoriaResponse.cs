using FinanceControl.Core.Domain.Enums;

namespace FinanceControl.Core.Domain.Responses
{
    public class CategoriaResponse
    {
        public int CategoriaId { get; set; }
        public string Descricao { get; set; } = string.Empty;
        public FinalidadeEnum Finalidade { get; set; }
    }
}
