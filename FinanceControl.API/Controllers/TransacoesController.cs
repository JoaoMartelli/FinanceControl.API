using FinanceControl.Core.Domain.Enums;
using FinanceControl.Core.Domain.Requests;
using FinanceControl.Core.Domain.Responses;
using FinanceControl.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace FinanceControl.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TransacoesController : ControllerBase
    {
        private readonly ITransacaoService _transacaoService;

        public TransacoesController(ITransacaoService transacaoService)
        {
            _transacaoService = transacaoService;
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Lista todas as transações cadastradas")]
        [ProducesResponseType(typeof(IEnumerable<TransacaoResponse>), 200)]
        [ProducesResponseType(typeof(object), 500)]
        public async Task<IActionResult> Listar()
        {
            try
            {
                var transacoes = await _transacaoService.ListarAsync();
                return Ok(transacoes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao listar transações", erro = ex.Message });
            }
        }

        [HttpGet("{id}")]
        [SwaggerOperation(Summary = "Obtém uma transação pelo ID")]
        [ProducesResponseType(typeof(TransacaoResponse), 200)]
        [ProducesResponseType(typeof(object), 400)]
        [ProducesResponseType(typeof(object), 404)]
        [ProducesResponseType(typeof(object), 500)]
        public async Task<IActionResult> ObterPorId([FromRoute] int id)
        {
            try
            {
                var transacao = await _transacaoService.ObterPorIdAsync(id);
                if (transacao == null)
                    return NotFound(new { mensagem = "Transação não encontrada" });

                return Ok(transacao);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao obter transação", erro = ex.Message });
            }
        }

        [HttpGet("pessoa/{pessoaId}")]
        [SwaggerOperation(Summary = "Obtém todas as transações de uma pessoa específica")]
        [ProducesResponseType(typeof(IEnumerable<TransacaoResponse>), 200)]
        [ProducesResponseType(typeof(object), 400)]
        [ProducesResponseType(typeof(object), 500)]
        public async Task<IActionResult> ObterPorPessoa([FromRoute] int pessoaId)
        {
            try
            {
                var transacoes = await _transacaoService.ObterPorPessoaIdAsync(pessoaId);
                return Ok(transacoes);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao obter transações por pessoa", erro = ex.Message });
            }
        }

        [HttpGet("categoria/{categoriaId}")]
        [SwaggerOperation(Summary = "Obtém todas as transações de uma categoria específica")]
        [ProducesResponseType(typeof(IEnumerable<TransacaoResponse>), 200)]
        [ProducesResponseType(typeof(object), 400)]
        [ProducesResponseType(typeof(object), 500)]
        public async Task<IActionResult> ObterPorCategoria([FromRoute] int categoriaId)
        {
            try
            {
                var transacoes = await _transacaoService.ObterPorCategoriaIdAsync(categoriaId);
                return Ok(transacoes);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao obter transações por categoria", erro = ex.Message });
            }
        }

        [HttpGet("tipo/{tipo}")]
        [SwaggerOperation(Summary = "Obtém todas as transações de um tipo específico (Receita ou Despesa)")]
        [ProducesResponseType(typeof(IEnumerable<TransacaoResponse>), 200)]
        [ProducesResponseType(typeof(object), 400)]
        [ProducesResponseType(typeof(object), 500)]
        public async Task<IActionResult> ObterPorTipo([FromRoute] TipoEnum tipo)
        {
            try
            {
                var transacoes = await _transacaoService.ObterPorTipoAsync(tipo);
                return Ok(transacoes);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao obter transações por tipo", erro = ex.Message });
            }
        }

        [HttpGet("totais/pessoa/{pessoaId}")]
        [SwaggerOperation(Summary = "Obtém o total de receitas, despesas e saldo de uma pessoa específica")]
        [ProducesResponseType(typeof(TotalPorPessoaResponse), 200)]
        [ProducesResponseType(typeof(object), 400)]
        [ProducesResponseType(typeof(object), 404)]
        [ProducesResponseType(typeof(object), 500)]
        public async Task<IActionResult> ObterTotalPorPessoa([FromRoute] int pessoaId)
        {
            try
            {
                var total = await _transacaoService.ObterTotalPorPessoaAsync(pessoaId);
                if (total == null)
                    return NotFound(new { mensagem = "Pessoa não encontrada" });

                return Ok(total);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao obter total por pessoa", erro = ex.Message });
            }
        }

        [HttpGet("totais/categoria/{categoriaId}")]
        [SwaggerOperation(Summary = "Obtém o total de receitas, despesas e total de uma categoria específica")]
        [ProducesResponseType(typeof(TotalPorCategoriaResponse), 200)]
        [ProducesResponseType(typeof(object), 400)]
        [ProducesResponseType(typeof(object), 404)]
        [ProducesResponseType(typeof(object), 500)]
        public async Task<IActionResult> ObterTotalPorCategoria([FromRoute] int categoriaId)
        {
            try
            {
                var total = await _transacaoService.ObterTotalPorCategoriaAsync(categoriaId);
                if (total == null)
                    return NotFound(new { mensagem = "Categoria não encontrada" });

                return Ok(total);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao obter total por categoria", erro = ex.Message });
            }
        }

        [HttpGet("totais/geral")]
        [SwaggerOperation(Summary = "Obtém o total geral de receitas, despesas e saldo de todas as transações")]
        [ProducesResponseType(typeof(TotalGeralResponse), 200)]
        [ProducesResponseType(typeof(object), 500)]
        public async Task<IActionResult> ObterTotalGeral()
        {
            try
            {
                var total = await _transacaoService.ObterTotalGeralAsync();
                return Ok(total);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao obter total geral", erro = ex.Message });
            }
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Cria uma nova transação")]
        [ProducesResponseType(typeof(TransacaoResponse), 201)]
        [ProducesResponseType(typeof(object), 400)]
        [ProducesResponseType(typeof(object), 500)]
        public async Task<IActionResult> Criar([FromBody] TransacaoRequest request)
        {
            try
            {
                var transacao = await _transacaoService.CriarAsync(request);
                return CreatedAtAction(nameof(ObterPorId), new { id = transacao.TransacaoId }, transacao);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao criar transação", erro = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [SwaggerOperation(Summary = "Atualiza uma transação existente")]
        [ProducesResponseType(typeof(TransacaoResponse), 200)]
        [ProducesResponseType(typeof(object), 400)]
        [ProducesResponseType(typeof(object), 404)]
        [ProducesResponseType(typeof(object), 500)]
        public async Task<IActionResult> Atualizar([FromRoute] int id, [FromBody] TransacaoRequest request)
        {
            try
            {
                var transacao = await _transacaoService.AtualizarAsync(id, request);
                if (transacao == null)
                    return NotFound(new { mensagem = "Transação não encontrada" });

                return Ok(transacao);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao atualizar transação", erro = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Remove uma transação pelo ID")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(object), 400)]
        [ProducesResponseType(typeof(object), 404)]
        [ProducesResponseType(typeof(object), 500)]
        public async Task<IActionResult> Remover([FromRoute] int id)
        {
            try
            {
                var removido = await _transacaoService.RemoverAsync(id);
                if (!removido)
                    return NotFound(new { mensagem = "Transação não encontrada" });

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao remover transação", erro = ex.Message });
            }
        }
    }
}
