using ControleEstoque.Models.DTOs;
using ControleEstoque.Service;
using Microsoft.AspNetCore.Mvc;

namespace ControleEstoque.Controllers
{
[ApiController]
[Route("/api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private readonly IProdutoService _service;

        public ProdutoController(IProdutoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> ObterTodos()
        { 
            var produtos = await _service.ListarAsync();
            return Ok(produtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var produto = await _service.ObterPorIdAsync(id);
            if (produto == null)
            {
                return NotFound();
            }
            return Ok(produto);
        }
        [HttpPost]
        public async Task<IActionResult> Criar([FromBody] ProdutoCreateDto dto)
        {
            try
            {
                var novoProduto = await _service.CriarAsync(dto);
                return CreatedAtAction(nameof(ObterPorId), new { id = novoProduto.Id }, novoProduto);
            }
            catch (ArgumentException ex)
            { 
                return BadRequest(ex.Message);
            }
            
        }
    }
}
