using FinanceControl.Core.Domain.Dtos;
using FinanceControl.Core.Domain.Requests;
using FinanceControl.Core.Domain.Responses;
using FinanceControl.Core.Interfaces;

namespace FinanceControl.Core.Services
{
    public class PessoaService : IPessoaService
    {
        private readonly IPessoaRepository _pessoaRepository;

        public PessoaService(IPessoaRepository pessoaRepository)
        {
            _pessoaRepository = pessoaRepository;
        }

        public async Task<PessoaResponse?> ObterPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID inválido");

            var pessoa = await _pessoaRepository.ObterPorIdAsync(id);
            if (pessoa == null) return null;

            return new PessoaResponse
            {
                PessoaId = pessoa.PessoaId,
                Nome = pessoa.Nome,
                Idade = pessoa.Idade
            };
        }

        public async Task<IEnumerable<PessoaResponse>> ListarAsync()
        {
            var pessoas = await _pessoaRepository.ListarAsync();
            return pessoas.Select(p => new PessoaResponse
            {
                PessoaId = p.PessoaId,
                Nome = p.Nome,
                Idade = p.Idade
            });
        }

        public async Task<PessoaResponse> CriarAsync(PessoaRequest request)
        {
            var pessoa = new Pessoa(request.Nome.Trim(), request.Idade);
            var pessoaCriada = await _pessoaRepository.AdicionarAsync(pessoa);

            return new PessoaResponse
            {
                PessoaId = pessoaCriada.PessoaId,
                Nome = pessoaCriada.Nome,
                Idade = pessoaCriada.Idade
            };
        }

        public async Task<PessoaResponse?> AtualizarAsync(int id, PessoaRequest request)
        {
            if (id <= 0)
                throw new ArgumentException("ID inválido");

            var pessoa = await _pessoaRepository.ObterPorIdAsync(id);
            if (pessoa == null) return null;

            pessoa.Nome = request.Nome.Trim();
            pessoa.Idade = request.Idade;

            await _pessoaRepository.AtualizarAsync(pessoa);

            return new PessoaResponse
            {
                PessoaId = pessoa.PessoaId,
                Nome = pessoa.Nome,
                Idade = pessoa.Idade
            };
        }

        public async Task<bool> RemoverAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID inválido");

            var pessoa = await _pessoaRepository.ObterPorIdAsync(id);
            if (pessoa == null) return false;

            await _pessoaRepository.RemoverAsync(id);
            return true;
        }
    }
}
