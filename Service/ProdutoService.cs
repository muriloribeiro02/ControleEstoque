using ControleEstoque.Models;
using ControleEstoque.Models.DTOs;
using ControleEstoque.Repository;

namespace ControleEstoque.Service
{
    public class ProdutoService : IProdutoService
    {
        private readonly IProdutoRepository _repository;

        public ProdutoService(IProdutoRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Produto>> ListarAsync()
        { 
            return await _repository.ObterTodosProdutosAsync();
        }

        public async Task<Produto?> ObterPorIdAsync(int id)
        { 
            return await _repository.ObterProdutoPorId(id);
        }

        public async Task<Produto> CriarAsync(ProdutoCreateDto dto)
        { 
            if (string.IsNullOrWhiteSpace(dto.Nome))
                throw new ArgumentException("O nome do produto é obrigatorio");
            if (dto.Quantidade < 0)
                throw new ArgumentException("A quantidade deve ser maior ou igual a zero");

            var produto = new Produto
            {
                Nome = dto.Nome,
                Descricao = dto.Descricao,
                Preco = dto.Preco,
                Quantidade = dto.Quantidade,
                Categoria = dto.Categoria
            };
            await _repository.AdicionarProduto(produto);
            return produto;
        }

        public async Task AtualizarAsync(Produto produto)
        { 
            var existente = await _repository.ObterProdutoPorId(produto.Id);
            if (existente == null)
                throw new KeyNotFoundException("Produto não encontrado");
            await _repository.AtualizarProduto(produto);
        }

        public async Task DeletarAsync(int id)
        { 
            var existente = await _repository.ObterProdutoPorId(id);
            if (existente == null)
                throw new KeyNotFoundException("Produto não encontrado");
            await _repository.DeletarProduto(id);
        }
    }
}
