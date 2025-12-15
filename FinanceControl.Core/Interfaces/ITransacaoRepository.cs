using FinanceControl.Core.Domain.Dtos;
using FinanceControl.Core.Domain.Enums;

namespace FinanceControl.Core.Interfaces
{
    public interface ITransacaoRepository
    {
        Task<Transacao?> ObterPorIdAsync(int id);
        Task<IEnumerable<Transacao>> ListarAsync();
        Task<Transacao> AdicionarAsync(Transacao entity);
        Task AtualizarAsync(Transacao entity);
        Task RemoverAsync(int id);
        Task<Transacao?> ObterPorIdComDetalhesAsync(int id);
        Task<IEnumerable<Transacao>> ListarComDetalhesAsync();
        Task<IEnumerable<Transacao>> ObterPorPessoaIdAsync(int pessoaId);
        Task<IEnumerable<Transacao>> ObterPorCategoriaIdAsync(int categoriaId);
        Task<IEnumerable<Transacao>> ObterPorTipoAsync(TipoEnum tipo);
        
        // Consultas de totais
        Task<decimal> ObterTotalPorPessoaIdAsync(int pessoaId);
        Task<decimal> ObterTotalPorPessoaIdETipoAsync(int pessoaId, TipoEnum tipo);
        Task<decimal> ObterTotalPorCategoriaIdAsync(int categoriaId);
        Task<decimal> ObterTotalPorCategoriaIdETipoAsync(int categoriaId, TipoEnum tipo);
    }
}
