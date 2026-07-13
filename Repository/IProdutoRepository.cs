using ControleEstoque.Models;

namespace ControleEstoque.Repository
{
    public interface IProdutoRepository
    {
        Task <List<Produto>> ObterTodosProdutosAsync();
        Task<Produto?> ObterProdutoPorId(int Id);
        Task AdicionarProduto(Produto produto);
        Task AtualizarProduto(Produto produto);

        Task DeletarProduto(int Id);
    }
}
