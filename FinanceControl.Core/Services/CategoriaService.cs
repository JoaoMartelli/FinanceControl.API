using FinanceControl.Core.Domain.Dtos;
using FinanceControl.Core.Domain.Requests;
using FinanceControl.Core.Domain.Responses;
using FinanceControl.Core.Interfaces;

namespace FinanceControl.Core.Services
{
    public class CategoriaService : ICategoriaService
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriaService(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public async Task<CategoriaResponse?> ObterPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID inválido");

            var categoria = await _categoriaRepository.ObterPorIdAsync(id);
            if (categoria == null) return null;

            return new CategoriaResponse
            {
                CategoriaId = categoria.CategoriaId,
                Descricao = categoria.Descricao,
                Finalidade = categoria.Finalidade
            };
        }

        public async Task<IEnumerable<CategoriaResponse>> ListarAsync()
        {
            var categorias = await _categoriaRepository.ListarAsync();
            return categorias.Select(c => new CategoriaResponse
            {
                CategoriaId = c.CategoriaId,
                Descricao = c.Descricao,
                Finalidade = c.Finalidade
            });
        }

        public async Task<CategoriaResponse> CriarAsync(CategoriaRequest request)
        {
            var categoria = new Categoria(request.Descricao.Trim(), request.Finalidade);
            var categoriaCriada = await _categoriaRepository.AdicionarAsync(categoria);

            return new CategoriaResponse
            {
                CategoriaId = categoriaCriada.CategoriaId,
                Descricao = categoriaCriada.Descricao,
                Finalidade = categoriaCriada.Finalidade
            };
        }

        public async Task<CategoriaResponse?> AtualizarAsync(int id, CategoriaRequest request)
        {
            if (id <= 0)
                throw new ArgumentException("ID inválido");

            var categoria = await _categoriaRepository.ObterPorIdAsync(id);
            if (categoria == null) return null;

            categoria.Descricao = request.Descricao.Trim();
            categoria.Finalidade = request.Finalidade;

            await _categoriaRepository.AtualizarAsync(categoria);

            return new CategoriaResponse
            {
                CategoriaId = categoria.CategoriaId,
                Descricao = categoria.Descricao,
                Finalidade = categoria.Finalidade
            };
        }

        public async Task<bool> RemoverAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID inválido");

            var categoria = await _categoriaRepository.ObterPorIdAsync(id);
            if (categoria == null) return false;

            await _categoriaRepository.RemoverAsync(id);
            return true;
        }
    }
}
