using GestaoLojaAPI.Entities;

namespace GestaoLojaAPI.Repositories
{
    public interface IProdutoRepository
    {
        Task<IEnumerable<Produto>> ObterProdutosPorCategoriaAsync(int categoriaId);
        Task<IEnumerable<Produto>> ObterProdutosPromocaoAsync();
        Task<IEnumerable<Produto>> ObterProdutosMaisVendidosAsync();
        Task<Produto> ObterDetalheProdutoAsync(int Id);
        Task<IEnumerable<Produto>> ObterTodosOsProdutos();
    }
}
