using FinanceControl.Core.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace FinanceControl.Core.Domain.Requests
{
    public class TransacaoRequest
    {
        [Required(ErrorMessage = "A descrição é obrigatória")]
        [MaxLength(200, ErrorMessage = "A descrição deve ter no máximo 200 caracteres")]
        [MinLength(3, ErrorMessage = "A descrição deve ter no mínimo 3 caracteres")]
        public string Descricao { get; set; } = string.Empty;

        [Required(ErrorMessage = "O valor é obrigatório")]
        [Range(0.01, double.MaxValue, ErrorMessage = "O valor deve ser maior que zero")]
        public decimal Valor { get; set; }

        [Required(ErrorMessage = "O tipo é obrigatório")]
        public TipoEnum Tipo { get; set; }

        [Required(ErrorMessage = "A categoria é obrigatória")]
        [Range(1, int.MaxValue, ErrorMessage = "ID da categoria inválido")]
        public int CategoriaId { get; set; }

        [Required(ErrorMessage = "A pessoa é obrigatória")]
        [Range(1, int.MaxValue, ErrorMessage = "ID da pessoa inválido")]
        public int PessoaId { get; set; }
    }
}
