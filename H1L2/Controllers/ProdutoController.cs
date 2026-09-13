using H1L2.Models;
using Microsoft.AspNetCore.Mvc;

namespace H1L2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private static readonly List<Produto> produtos = new();

        [HttpPost]
        public IActionResult AdicionarProduto(Produto produto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            produtos.Add(produto);

            return Ok(produto);
        }

        [HttpGet]
        public IActionResult BuscarTodos()
        {
            return Ok(produtos);
        }
    }
}