using FinanceControl.Core.Domain.Dtos;
using FinanceControl.Core.Interfaces;
using FinanceControl.Core.Repositorys.BaseRepository;
using FinanceControl.Core.Repositorys.Context;
using Microsoft.EntityFrameworkCore;

namespace FinanceControl.Core.Repositorys
{
    public class CategoriaRepository : BaseRepositorio, ICategoriaRepository
    {
        public CategoriaRepository(FinanceControlContext context) : base(context)
        {
        }

        public async Task<Categoria?> ObterPorIdAsync(int id)
        {
            return await _contexto.Categorias.FirstOrDefaultAsync(c => c.CategoriaId == id);
        }

        public async Task<IEnumerable<Categoria>> ListarAsync()
        {
            return await _contexto.Categorias.ToListAsync();
        }

        public async Task<Categoria> AdicionarAsync(Categoria entity)
        {
            _contexto.Categorias.Add(entity);
            await _contexto.SaveChangesAsync();
            return entity;
        }

        public async Task AtualizarAsync(Categoria entity)
        {
            _contexto.Categorias.Update(entity);
            await _contexto.SaveChangesAsync();
        }

        public async Task RemoverAsync(int id)
        {
            var categoria = await ObterPorIdAsync(id);
            if (categoria != null)
            {
                _contexto.Categorias.Remove(categoria);
                await _contexto.SaveChangesAsync();
            }
        }

        public async Task<Categoria?> ObterPorIdComTransacoesAsync(int id)
        {
            return await _contexto.Categorias
                .Include(c => c.Transacoes)
                    .ThenInclude(t => t.Pessoa)
                .FirstOrDefaultAsync(c => c.CategoriaId == id);
        }

        public async Task<IEnumerable<Categoria>> ListarComTransacoesAsync()
        {
            return await _contexto.Categorias
                .Include(c => c.Transacoes)
                    .ThenInclude(t => t.Pessoa)
                .ToListAsync();
        }
    }
}
