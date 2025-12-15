using FinanceControl.Core.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace FinanceControl.Core.Domain.Requests
{
    public class CategoriaRequest
    {
        [Required(ErrorMessage = "A descrição é obrigatória")]
        [MaxLength(100, ErrorMessage = "A descrição deve ter no máximo 100 caracteres")]
        [MinLength(3, ErrorMessage = "A descrição deve ter no mínimo 3 caracteres")]
        public string Descricao { get; set; } = string.Empty;

        [Required(ErrorMessage = "A finalidade é obrigatória")]
        public FinalidadeEnum Finalidade { get; set; }
    }
}
