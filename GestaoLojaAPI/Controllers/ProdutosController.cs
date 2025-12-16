using GestaoLojaAPI.Data;
using GestaoLojaAPI.Entities;
using GestaoLojaAPI.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace GestaoLojaAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IProdutoRepository _produtoRepository;
        public ProdutosController(ApplicationDbContext context,
            IProdutoRepository produtoRepository)
        {
            _context = context;
            _produtoRepository = produtoRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<Produto>> GetAll()
        {
            return await _produtoRepository.ObterTodosOsProdutos();
        }

        [HttpGet("{id}")]
        //public async Task<Produto> GetProduto(int id)
        public async Task<IActionResult> GetDetalhe(int id)
        {
            var resultado = await _produtoRepository.ObterDetalheProdutoAsync(id);
            if (resultado==null)
            {
                return NotFound(new {mensagem="Product not found"});
            }
            else
            {
                return Ok(resultado);
            }
                
        }
        [HttpGet("/api/Produtos/maisVendidos")]
        public async Task<IEnumerable<Produto>> GetMaisVendidos()
        {
            return await _produtoRepository.ObterProdutosMaisVendidosAsync();
        }

        [HttpGet("/api/Produtos/promocao")]
        public async Task<IEnumerable<Produto>> GetPromocao()
        {
            return await _produtoRepository.ObterProdutosPromocaoAsync();
        }

        [HttpGet("/api/Produtos/categoria{id}")]
        public async Task<IEnumerable<Produto>> GetCategoria (int id)
        {
            return await _produtoRepository.ObterProdutosPorCategoriaAsync(id);
        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> DeleteCategoria(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null)
            {
                return NotFound();
            }

            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPost]//adicionar
        public async Task<ActionResult<Produto>> PostCategoria(Produto produtos)
        {
            _context.Produtos.Add(produtos);
            await _context.SaveChangesAsync();
            return CreatedAtAction("GetProduto", new { id = produtos.Id }, produtos);
        }

        [HttpPut("{id}")]//update
        public async Task<IActionResult> PutProduto(int id, Produto produtos)
        {
            if (id != produtos.Id)
            {
                return BadRequest();
            }

            _context.Entry(produtos).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                return Ok(produtos);
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProdutoExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        private bool ProdutoExists(int id)
        {
            return _context.Produtos.Any(e => e.Id == id);
        }

    }
}
        