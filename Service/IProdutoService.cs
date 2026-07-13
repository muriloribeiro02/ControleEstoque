using ControleEstoque.Models;
using ControleEstoque.Models.DTOs;

namespace ControleEstoque.Service
{
    public interface IProdutoService
    {
        Task<List<Produto>> ListarAsync();
        Task<Produto?> ObterPorIdAsync(int id);
        Task <Produto> CriarAsync(ProdutoCreateDto dto);
        Task AtualizarAsync(Produto produto);
        Task DeletarAsync(int id);
    }
}
