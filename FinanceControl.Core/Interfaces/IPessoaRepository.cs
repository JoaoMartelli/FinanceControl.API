using FinanceControl.Core.Domain.Dtos;

namespace FinanceControl.Core.Interfaces
{
    public interface IPessoaRepository
    {
        Task<Pessoa?> ObterPorIdAsync(int id);
        Task<IEnumerable<Pessoa>> ListarAsync();
        Task<Pessoa> AdicionarAsync(Pessoa entity);
        Task AtualizarAsync(Pessoa entity);
        Task RemoverAsync(int id);
        Task<Pessoa?> ObterPorIdComTransacoesAsync(int id);
        Task<IEnumerable<Pessoa>> ListarComTransacoesAsync();
    }
}
