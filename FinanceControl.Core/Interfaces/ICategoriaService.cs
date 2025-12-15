using FinanceControl.Core.Domain.Requests;
using FinanceControl.Core.Domain.Responses;

namespace FinanceControl.Core.Interfaces
{
    public interface ICategoriaService
    {
        Task<CategoriaResponse?> ObterPorIdAsync(int id);
        Task<IEnumerable<CategoriaResponse>> ListarAsync();
        Task<CategoriaResponse> CriarAsync(CategoriaRequest request);
        Task<CategoriaResponse?> AtualizarAsync(int id, CategoriaRequest request);
        Task<bool> RemoverAsync(int id);
    }
}
