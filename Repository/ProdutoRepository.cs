using ControleEstoque.Data;
using ControleEstoque.Models;
using Microsoft.EntityFrameworkCore;


namespace ControleEstoque.Repository
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly AppDbContext _context;
        public ProdutoRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Produto>> ObterTodosProdutosAsync()
        { 
            return await _context.Produtos.ToListAsync();
        }
        public async Task<Produto?> ObterProdutoPorId(int Id)
        {
            return await _context.Produtos.FindAsync(Id);
        }
        public async Task AdicionarProduto(Produto produto)
        { 
            _context.Produtos.Add(produto);
            await _context.SaveChangesAsync();
        }
        public async Task AtualizarProduto(Produto produto)
        { 
            _context.Produtos.Update(produto);
            await _context.SaveChangesAsync();
        }
        public async Task DeletarProduto(int Id)
        {
            var produto = await _context.Produtos.FindAsync(Id);
            if (produto != null)
            {
                _context.Produtos.Remove(produto);
                await _context.SaveChangesAsync();
            }
        }
    }
}
