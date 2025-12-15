using FinanceControl.Core.Domain.Dtos;

namespace FinanceControl.Core.Interfaces
{
    public interface ICategoriaRepository
    {
        Task<Categoria?> ObterPorIdAsync(int id);
        Task<IEnumerable<Categoria>> ListarAsync();
        Task<Categoria> AdicionarAsync(Categoria entity);
        Task AtualizarAsync(Categoria entity);
        Task RemoverAsync(int id);
        Task<Categoria?> ObterPorIdComTransacoesAsync(int id);
        Task<IEnumerable<Categoria>> ListarComTransacoesAsync();
    }
}
