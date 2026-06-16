using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;
using Swarovski.Api.Interfaces;
using Swarovski.Api.ViewModels;

namespace Swarovski.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutoController : ControllerBase
    {
        private readonly IProdutoRepository _produtoRepository;

        public ProdutoController(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        [HttpGet]
        
        public async Task<IActionResult> Get()
        {
            try
            {
                var produtos = await _produtoRepository.ListarTodosAsync();
                return Ok(produtos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Ocorreu um erro ao listar os produtos", erro = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var produto = await _produtoRepository.BuscarPorIdAsync(id);
                if (produto == null)
                    return NotFound(new { mensagem = "Produto não encontrado" });
                return Ok(produto);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Ocorreu um erro ao buscar o produto", erro = ex.Message });
            }
        }

        [HttpPut("{id}")]
       
        public async Task<IActionResult> Put(int id, ProdutoResponseViewModel request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            try
            {
                var resultado = await _produtoRepository.AtualizarAsync(id, request);
                if (!resultado)
                    return NotFound(new { mensagem = "Produto não encontrado para atualização" });
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao atualizar o produto", erro = ex.Message });
            }
        }


        [HttpPost]
       
        public async Task<IActionResult> Post(ProdutoRequestViewModel request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var produto = await _produtoRepository.CadastrarAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = produto.Id }, produto);

            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao cadastrar o produto", erro = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var resultado = await _produtoRepository.RemoverAsync(id);

                if (!resultado)
                    return NotFound(new { mensagem = "Produto não encontrado" });

                return Ok(new { mensagem = "Produto deletado com sucesso" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao excluir o Produto", erro = ex.Message });
            }
        }







    }
  }


