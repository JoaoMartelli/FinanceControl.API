using FinanceControl.Core.Domain.Requests;
using FinanceControl.Core.Domain.Responses;

namespace FinanceControl.Core.Interfaces
{
    public interface IPessoaService
    {
        Task<PessoaResponse?> ObterPorIdAsync(int id);
        Task<IEnumerable<PessoaResponse>> ListarAsync();
        Task<PessoaResponse> CriarAsync(PessoaRequest request);
        Task<PessoaResponse?> AtualizarAsync(int id, PessoaRequest request);
        Task<bool> RemoverAsync(int id);
    }
}
