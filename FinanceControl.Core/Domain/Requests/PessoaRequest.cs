using System.ComponentModel.DataAnnotations;

namespace FinanceControl.Core.Domain.Requests
{
    public class PessoaRequest
    {
        [Required(ErrorMessage = "O nome é obrigatório")]
        [MaxLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres")]
        [MinLength(3, ErrorMessage = "O nome deve ter no mínimo 3 caracteres")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "A idade é obrigatória")]
        [Range(1, 150, ErrorMessage = "A idade deve estar entre 1 e 150 anos")]
        public int Idade { get; set; }
    }
}
