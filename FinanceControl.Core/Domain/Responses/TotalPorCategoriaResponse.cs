namespace FinanceControl.Core.Domain.Responses
{
    public class TotalPorCategoriaResponse
    {
        public int CategoriaId { get; set; }
        public string CategoriaNome { get; set; } = string.Empty;
        public decimal TotalReceitas { get; set; }
        public decimal TotalDespesas { get; set; }
        public decimal Total { get; set; }
    }
}
