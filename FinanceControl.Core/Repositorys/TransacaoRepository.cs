using FinanceControl.Core.Domain.Dtos;
using FinanceControl.Core.Domain.Enums;
using FinanceControl.Core.Interfaces;
using FinanceControl.Core.Repositorys.BaseRepository;
using FinanceControl.Core.Repositorys.Context;
using Microsoft.EntityFrameworkCore;

namespace FinanceControl.Core.Repositorys
{
    public class TransacaoRepository : BaseRepositorio, ITransacaoRepository
    {
        public TransacaoRepository(FinanceControlContext context) : base(context)
        {
        }

        public async Task<Transacao?> ObterPorIdAsync(int id)
        {
            return await _contexto.Transacoes.FirstOrDefaultAsync(t => t.TransacaoId == id);
        }

        public async Task<IEnumerable<Transacao>> ListarAsync()
        {
            return await _contexto.Transacoes.ToListAsync();
        }

        public async Task<Transacao> AdicionarAsync(Transacao entity)
        {
            _contexto.Transacoes.Add(entity);
            await _contexto.SaveChangesAsync();
            return entity;
        }

        public async Task AtualizarAsync(Transacao entity)
        {
            _contexto.Transacoes.Update(entity);
            await _contexto.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var transacao = await ObterPorIdAsync(id);
            if (transacao != null)
            {
                _contexto.Transacoes.Remove(transacao);
                await _contexto.SaveChangesAsync();
            }
        }

        public async Task<Transacao?> ObterPorIdComDetalhesAsync(int id)
        {
            return await _contexto.Transacoes
                .Include(t => t.Categoria)
                .Include(t => t.Pessoa)
                .FirstOrDefaultAsync(t => t.TransacaoId == id);
        }

        public async Task<IEnumerable<Transacao>> ListarComDetalhesAsync()
        {
            return await _contexto.Transacoes
                .Include(t => t.Categoria)
                .Include(t => t.Pessoa)
                .ToListAsync();
        }

        public async Task<IEnumerable<Transacao>> ObterPorPessoaIdAsync(int pessoaId)
        {
            return await _contexto.Transacoes
                .Include(t => t.Categoria)
                .Include(t => t.Pessoa)
                .Where(t => t.PessoaId == pessoaId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Transacao>> ObterPorCategoriaIdAsync(int categoriaId)
        {
            return await _contexto.Transacoes
                .Include(t => t.Categoria)
                .Include(t => t.Pessoa)
                .Where(t => t.CategoriaId == categoriaId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Transacao>> ObterPorTipoAsync(TipoEnum tipo)
        {
            return await _contexto.Transacoes
                .Include(t => t.Categoria)
                .Include(t => t.Pessoa)
                .Where(t => t.Tipo == tipo)
                .ToListAsync();
        }

        // Consultas de totais por pessoa
        public async Task<decimal> ObterTotalPorPessoaIdAsync(int pessoaId)
        {
            return await _contexto.Transacoes
                .Where(t => t.PessoaId == pessoaId)
                .SumAsync(t => t.Valor);
        }

        public async Task<decimal> ObterTotalPorPessoaIdETipoAsync(int pessoaId, TipoEnum tipo)
        {
            return await _contexto.Transacoes
                .Where(t => t.PessoaId == pessoaId && t.Tipo == tipo)
                .SumAsync(t => t.Valor);
        }

        // Consultas de totais por categoria
        public async Task<decimal> ObterTotalPorCategoriaIdAsync(int categoriaId)
        {
            return await _contexto.Transacoes
                .Where(t => t.CategoriaId == categoriaId)
                .SumAsync(t => t.Valor);
        }

        public async Task<decimal> ObterTotalPorCategoriaIdETipoAsync(int categoriaId, TipoEnum tipo)
        {
            return await _contexto.Transacoes
                .Where(t => t.CategoriaId == categoriaId && t.Tipo == tipo)
                .SumAsync(t => t.Valor);
        }
    }
}
