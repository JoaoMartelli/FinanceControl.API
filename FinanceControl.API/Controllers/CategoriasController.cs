using FinanceControl.Core.Domain.Requests;
using FinanceControl.Core.Domain.Responses;
using FinanceControl.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace FinanceControl.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriaService _categoriaService;

        public CategoriasController(ICategoriaService categoriaService)
        {
            _categoriaService = categoriaService;
        }

        [HttpGet]
        [SwaggerOperation(Summary = "Lista todas as categorias cadastradas")]
        [ProducesResponseType(typeof(IEnumerable<CategoriaResponse>), 200)]
        [ProducesResponseType(typeof(object), 500)]
        public async Task<IActionResult> Listar()
        {
            try
            {
                var categorias = await _categoriaService.ListarAsync();
                return Ok(categorias);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao listar categorias", erro = ex.Message });
            }
        }

        [HttpGet("{id}")]
        [SwaggerOperation(Summary = "Obtém uma categoria pelo ID")]
        [ProducesResponseType(typeof(CategoriaResponse), 200)]
        [ProducesResponseType(typeof(object), 400)]
        [ProducesResponseType(typeof(object), 404)]
        [ProducesResponseType(typeof(object), 500)]
        public async Task<IActionResult> ObterPorId([FromRoute] int id)
        {
            try
            {
                var categoria = await _categoriaService.ObterPorIdAsync(id);
                if (categoria == null)
                    return NotFound(new { mensagem = "Categoria não encontrada" });

                return Ok(categoria);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao obter categoria", erro = ex.Message });
            }
        }

        [HttpPost]
        [SwaggerOperation(Summary = "Cria uma nova categoria")]
        [ProducesResponseType(typeof(CategoriaResponse), 201)]
        [ProducesResponseType(typeof(object), 400)]
        [ProducesResponseType(typeof(object), 500)]
        public async Task<IActionResult> Criar([FromBody] CategoriaRequest request)
        {
            try
            {
                var categoria = await _categoriaService.CriarAsync(request);
                return CreatedAtAction(nameof(ObterPorId), new { id = categoria.CategoriaId }, categoria);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao criar categoria", erro = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [SwaggerOperation(Summary = "Atualiza uma categoria existente")]
        [ProducesResponseType(typeof(CategoriaResponse), 200)]
        [ProducesResponseType(typeof(object), 400)]
        [ProducesResponseType(typeof(object), 404)]
        [ProducesResponseType(typeof(object), 500)]
        public async Task<IActionResult> Atualizar([FromRoute] int id, [FromBody] CategoriaRequest request)
        {
            try
            {
                var categoria = await _categoriaService.AtualizarAsync(id, request);
                if (categoria == null)
                    return NotFound(new { mensagem = "Categoria não encontrada" });

                return Ok(categoria);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao atualizar categoria", erro = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        [SwaggerOperation(Summary = "Remove uma categoria pelo ID")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(object), 400)]
        [ProducesResponseType(typeof(object), 404)]
        [ProducesResponseType(typeof(object), 500)]
        public async Task<IActionResult> Remover([FromRoute] int id)
        {
            try
            {
                var removido = await _categoriaService.RemoverAsync(id);
                if (!removido)
                    return NotFound(new { mensagem = "Categoria não encontrada" });

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao remover categoria", erro = ex.Message });
            }
        }
    }
}
