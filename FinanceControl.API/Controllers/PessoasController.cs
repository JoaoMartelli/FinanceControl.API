using FinanceControl.Core.Domain.Requests;
using FinanceControl.Core.Domain.Responses;
using FinanceControl.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace FinanceControl.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PessoasController : ControllerBase
    {
        private readonly IPessoaService _pessoaService;

        public PessoasController(IPessoaService pessoaService)
        {
            _pessoaService = pessoaService;
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Lista todas as pessoas cadastradas")]
        [ProducesResponseType(typeof(IEnumerable<PessoaResponse>), 200)]
        [ProducesResponseType(typeof(object), 500)]
        public async Task<IActionResult> Listar()
        {
            try
            {
                var pessoas = await _pessoaService.ListarAsync();
                return Ok(pessoas);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao listar pessoas", erro = ex.Message });
            }
        }

        [HttpGet("{id}")]
        [SwaggerOperation(Summary = "Obtém uma pessoa pelo ID")]
        [ProducesResponseType(typeof(PessoaResponse), 200)]
        [ProducesResponseType(typeof(object), 400)]
        [ProducesResponseType(typeof(object), 404)]
        [ProducesResponseType(typeof(object), 500)]
        public async Task<IActionResult> ObterPorId([FromRoute] int id)
        {
            try
            {
                var pessoa = await _pessoaService.ObterPorIdAsync(id);
                if (pessoa == null)
                    return NotFound(new { mensagem = "Pessoa não encontrada" });

                return Ok(pessoa);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao obter pessoa", erro = ex.Message });
            }
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Cria uma nova pessoa")]
        [ProducesResponseType(typeof(PessoaResponse), 201)]
        [ProducesResponseType(typeof(object), 400)]
        [ProducesResponseType(typeof(object), 500)]
        public async Task<IActionResult> Criar([FromBody] PessoaRequest request)
        {
            try
            {
                var pessoa = await _pessoaService.CriarAsync(request);
                return CreatedAtAction(nameof(ObterPorId), new { id = pessoa.PessoaId }, pessoa);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao criar pessoa", erro = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [SwaggerOperation(Summary = "Atualiza uma pessoa existente")]
        [ProducesResponseType(typeof(PessoaResponse), 200)]
        [ProducesResponseType(typeof(object), 400)]
        [ProducesResponseType(typeof(object), 404)]
        [ProducesResponseType(typeof(object), 500)]
        public async Task<IActionResult> Atualizar([FromRoute] int id, [FromBody] PessoaRequest request)
        {
            try
            {
                var pessoa = await _pessoaService.AtualizarAsync(id, request);
                if (pessoa == null)
                    return NotFound(new { mensagem = "Pessoa não encontrada" });

                return Ok(pessoa);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao atualizar pessoa", erro = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Remove uma pessoa pelo ID")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(object), 400)]
        [ProducesResponseType(typeof(object), 404)]
        [ProducesResponseType(typeof(object), 500)]
        public async Task<IActionResult> Remover([FromRoute] int id)
        {
            try
            {
                var removido = await _pessoaService.RemoverAsync(id);
                if (!removido)
                    return NotFound(new { mensagem = "Pessoa não encontrada" });

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao remover pessoa", erro = ex.Message });
            }
        }
    }
}
