using FinanceControl.Core.Domain.Dtos;
using FinanceControl.Core.Interfaces;
using FinanceControl.Core.Repositorys.BaseRepository;
using FinanceControl.Core.Repositorys.Context;
using Microsoft.EntityFrameworkCore;

namespace FinanceControl.Core.Repositorys
{
    public class PessoaRepository : BaseRepositorio, IPessoaRepository
    {
        public PessoaRepository(FinanceControlContext context) : base(context)
        {
        }

        public async Task<Pessoa?> ObterPorIdAsync(int id)
        {
            return await _contexto.Pessoas.FirstOrDefaultAsync(p => p.PessoaId == id);
        }

        public async Task<IEnumerable<Pessoa>> ListarAsync()
        {
            return await _contexto.Pessoas.ToListAsync();
        }

        public async Task<Pessoa> AdicionarAsync(Pessoa entity)
        {
            _contexto.Pessoas.Add(entity);
            await _contexto.SaveChangesAsync();
            return entity;
        }

        public async Task AtualizarAsync(Pessoa entity)
        {
            _contexto.Pessoas.Update(entity);
            await _contexto.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var pessoa = await ObterPorIdAsync(id);
            if (pessoa != null)
            {
                _contexto.Pessoas.Remove(pessoa);
                await _contexto.SaveChangesAsync();
            }
        }

        public async Task<Pessoa?> ObterPorIdComTransacoesAsync(int id)
        {
            return await _contexto.Pessoas
                .Include(p => p.Transacoes)
                    .ThenInclude(t => t.Categoria)
                .FirstOrDefaultAsync(p => p.PessoaId == id);
        }

        public async Task<IEnumerable<Pessoa>> ListarComTransacoesAsync()
        {
            return await _contexto.Pessoas
                .Include(p => p.Transacoes)
                    .ThenInclude(t => t.Categoria)
                .ToListAsync();
        }
    }
}
