using FinanceControl.Core.Domain.Dtos;
using FinanceControl.Core.Domain.Enums;
using FinanceControl.Core.Domain.Requests;
using FinanceControl.Core.Domain.Responses;
using FinanceControl.Core.Interfaces;

namespace FinanceControl.Core.Services
{
    public class TransacaoService : ITransacaoService
    {
        private readonly ITransacaoRepository _transacaoRepository;
        private readonly IPessoaRepository _pessoaRepository;
        private readonly ICategoriaRepository _categoriaRepository;

        public TransacaoService(
            ITransacaoRepository transacaoRepository,
            IPessoaRepository pessoaRepository,
            ICategoriaRepository categoriaRepository)
        {
            _transacaoRepository = transacaoRepository;
            _pessoaRepository = pessoaRepository;
            _categoriaRepository = categoriaRepository;
        }

        public async Task<TransacaoResponse?> ObterPorIdAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID inválido");

            var transacao = await _transacaoRepository.ObterPorIdComDetalhesAsync(id);
            if (transacao == null) return null;

            return MapearParaResponse(transacao);
        }

        public async Task<IEnumerable<TransacaoResponse>> ListarAsync()
        {
            var transacoes = await _transacaoRepository.ListarComDetalhesAsync();
            return transacoes.Select(MapearParaResponse);
        }

        public async Task<IEnumerable<TransacaoResponse>> ObterPorPessoaIdAsync(int pessoaId)
        {
            if (pessoaId <= 0)
                throw new ArgumentException("ID da pessoa inválido");

            var transacoes = await _transacaoRepository.ObterPorPessoaIdAsync(pessoaId);
            return transacoes.Select(MapearParaResponse);
        }

        public async Task<IEnumerable<TransacaoResponse>> ObterPorCategoriaIdAsync(int categoriaId)
        {
            if (categoriaId <= 0)
                throw new ArgumentException("ID da categoria inválido");

            var transacoes = await _transacaoRepository.ObterPorCategoriaIdAsync(categoriaId);
            return transacoes.Select(MapearParaResponse);
        }

        public async Task<IEnumerable<TransacaoResponse>> ObterPorTipoAsync(TipoEnum tipo)
        {
            if (!Enum.IsDefined(typeof(TipoEnum), tipo))
                throw new ArgumentException("Tipo inválido");

            var transacoes = await _transacaoRepository.ObterPorTipoAsync(tipo);
            return transacoes.Select(MapearParaResponse);
        }

        public async Task<TransacaoResponse> CriarAsync(TransacaoRequest request)
        {
            var pessoa = await _pessoaRepository.ObterPorIdAsync(request.PessoaId);
            if (pessoa == null)
                throw new ArgumentException("Pessoa não encontrada");

            var categoria = await _categoriaRepository.ObterPorIdAsync(request.CategoriaId);
            if (categoria == null)
                throw new ArgumentException("Categoria não encontrada");

            if (request.Tipo == TipoEnum.Despesa && categoria.Finalidade == FinalidadeEnum.Receita)
                throw new ArgumentException("Não é possível registrar uma despesa em uma categoria de receita");

            if (request.Tipo == TipoEnum.Receita && categoria.Finalidade == FinalidadeEnum.Despesa)
                throw new ArgumentException("Não é possível registrar uma receita em uma categoria de despesa");

            var transacao = new Transacao(
                request.Descricao.Trim(),
                request.Valor,
                request.Tipo,
                request.CategoriaId,
                request.PessoaId
            );

            var transacaoCriada = await _transacaoRepository.AdicionarAsync(transacao);
            var transacaoCompleta = await _transacaoRepository.ObterPorIdComDetalhesAsync(transacaoCriada.TransacaoId);

            return MapearParaResponse(transacaoCompleta!);
        }

        public async Task<TransacaoResponse?> AtualizarAsync(int id, TransacaoRequest request)
        {
            if (id <= 0)
                throw new ArgumentException("ID inválido");

            var transacao = await _transacaoRepository.ObterPorIdAsync(id);
            if (transacao == null) return null;

            var pessoa = await _pessoaRepository.ObterPorIdAsync(request.PessoaId);
            if (pessoa == null)
                throw new ArgumentException("Pessoa não encontrada");

            var categoria = await _categoriaRepository.ObterPorIdAsync(request.CategoriaId);
            if (categoria == null)
                throw new ArgumentException("Categoria não encontrada");

            if (request.Tipo == TipoEnum.Despesa && categoria.Finalidade == FinalidadeEnum.Receita)
                throw new ArgumentException("Não é possível registrar uma despesa em uma categoria de receita");

            if (request.Tipo == TipoEnum.Receita && categoria.Finalidade == FinalidadeEnum.Despesa)
                throw new ArgumentException("Não é possível registrar uma receita em uma categoria de despesa");

            transacao.Descricao = request.Descricao.Trim();
            transacao.Valor = request.Valor;
            transacao.Tipo = request.Tipo;
            transacao.CategoriaId = request.CategoriaId;
            transacao.PessoaId = request.PessoaId;

            await _transacaoRepository.AtualizarAsync(transacao);

            var transacaoAtualizada = await _transacaoRepository.ObterPorIdComDetalhesAsync(id);
            return MapearParaResponse(transacaoAtualizada!);
        }

        public async Task<bool> RemoverAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("ID inválido");

            var transacao = await _transacaoRepository.ObterPorIdAsync(id);
            if (transacao == null) return false;

            await _transacaoRepository.RemoverAsync(id);
            return true;
        }

        public async Task<TotalPorPessoaResponse?> ObterTotalPorPessoaAsync(int pessoaId)
        {
            if (pessoaId <= 0)
                throw new ArgumentException("ID da pessoa inválido");

            var pessoa = await _pessoaRepository.ObterPorIdAsync(pessoaId);
            if (pessoa == null) return null;

            var totalReceitas = await _transacaoRepository.ObterTotalPorPessoaIdETipoAsync(pessoaId, TipoEnum.Receita);
            var totalDespesas = await _transacaoRepository.ObterTotalPorPessoaIdETipoAsync(pessoaId, TipoEnum.Despesa);

            return new TotalPorPessoaResponse
            {
                PessoaId = pessoa.PessoaId,
                PessoaNome = pessoa.Nome,
                TotalReceitas = totalReceitas,
                TotalDespesas = totalDespesas,
                Saldo = totalReceitas - totalDespesas
            };
        }

        public async Task<TotalPorCategoriaResponse?> ObterTotalPorCategoriaAsync(int categoriaId)
        {
            if (categoriaId <= 0)
                throw new ArgumentException("ID da categoria inválido");

            var categoria = await _categoriaRepository.ObterPorIdAsync(categoriaId);
            if (categoria == null) return null;

            var totalReceitas = await _transacaoRepository.ObterTotalPorCategoriaIdETipoAsync(categoriaId, TipoEnum.Receita);
            var totalDespesas = await _transacaoRepository.ObterTotalPorCategoriaIdETipoAsync(categoriaId, TipoEnum.Despesa);

            return new TotalPorCategoriaResponse
            {
                CategoriaId = categoria.CategoriaId,
                CategoriaNome = categoria.Descricao,
                TotalReceitas = totalReceitas,
                TotalDespesas = totalDespesas,
                Total = totalReceitas - totalDespesas
            };
        }

        public async Task<TotalGeralResponse> ObterTotalGeralAsync()
        {
            var todasTransacoes = await _transacaoRepository.ListarAsync();

            var totalReceitas = todasTransacoes
                .Where(t => t.Tipo == TipoEnum.Receita)
                .Sum(t => t.Valor);

            var totalDespesas = todasTransacoes
                .Where(t => t.Tipo == TipoEnum.Despesa)
                .Sum(t => t.Valor);

            return new TotalGeralResponse
            {
                TotalReceitas = totalReceitas,
                TotalDespesas = totalDespesas,
                Saldo = totalReceitas - totalDespesas
            };
        }

        private TransacaoResponse MapearParaResponse(Transacao transacao)
        {
            return new TransacaoResponse
            {
                TransacaoId = transacao.TransacaoId,
                Descricao = transacao.Descricao,
                Valor = transacao.Valor,
                Tipo = transacao.Tipo,
                CategoriaId = transacao.CategoriaId,
                CategoriaNome = transacao.Categoria?.Descricao ?? string.Empty,
                PessoaId = transacao.PessoaId,
                PessoaNome = transacao.Pessoa?.Nome ?? string.Empty
            };
        }
    }
}
