using FinanceControl.Core.Domain.Enums;
using FinanceControl.Core.Domain.Requests;
using FinanceControl.Core.Domain.Responses;

namespace FinanceControl.Core.Interfaces
{
    public interface ITransacaoService
    {
        Task<TransacaoResponse?> ObterPorIdAsync(int id);
        Task<IEnumerable<TransacaoResponse>> ListarAsync();
        Task<IEnumerable<TransacaoResponse>> ObterPorPessoaIdAsync(int pessoaId);
        Task<IEnumerable<TransacaoResponse>> ObterPorCategoriaIdAsync(int categoriaId);
        Task<IEnumerable<TransacaoResponse>> ObterPorTipoAsync(TipoEnum tipo);
        Task<TransacaoResponse> CriarAsync(TransacaoRequest request);
        Task<TransacaoResponse?> AtualizarAsync(int id, TransacaoRequest request);
        Task<bool> RemoverAsync(int id);
        Task<TotalPorPessoaResponse?> ObterTotalPorPessoaAsync(int pessoaId);
        Task<TotalPorCategoriaResponse?> ObterTotalPorCategoriaAsync(int categoriaId);
        Task<TotalGeralResponse> ObterTotalGeralAsync();
    }
}
