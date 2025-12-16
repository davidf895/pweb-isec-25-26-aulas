using GestaoLojaAPI.Data;
using GestaoLojaAPI.Entities;
using Microsoft.EntityFrameworkCore;


namespace GestaoLojaAPI.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly ApplicationDbContext dbContext;

        public ProdutoRepository(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        public async Task<IEnumerable<Produto>> ObterProdutosPorCategoriaAsync(int categoriaId)
        {
            return await dbContext.Produtos
                .Include(x=>x.categoria)
                .Where(y=>y.categoria.Id == categoriaId)
                .OrderBy(x=>x.Nome)
                .ToListAsync();
        }

        public async Task<IEnumerable<Produto>> ObterProdutosPromocaoAsync()
        {
            return await dbContext.Produtos
                .Where(x=> x.Promocao == true)
                .OrderBy(O => O.Nome)
                .ToListAsync();
        }

        public async Task<IEnumerable<Produto>> ObterProdutosMaisVendidosAsync()
        {
            return await dbContext.Produtos
                .Where(x => x.MaisVendido == true)
                .OrderBy(O => O.Nome)
                .ToListAsync();
        }

        public async Task<Produto> ObterDetalheProdutoAsync(int Id)
        {
            return await dbContext.Produtos
                .Where(x => x.Id == Id).FirstOrDefaultAsync();            
        }

        public async Task<IEnumerable<Produto>> ObterTodosOsProdutos()
        {
            return await dbContext.Produtos
                .OrderBy(O => O.Nome)
                .ToListAsync();
        }
    }
}

