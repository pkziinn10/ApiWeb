using ApiWeb.Data;
using ApiWeb.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ApiWeb.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProdutoController : ControllerBase
    {
        private readonly AppDbContext _context;
        public ProdutoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<List<ProdutoModel>> BuscarProduto()
        {
            var produtos = _context.Produto.ToList();
            return Ok(produtos);
        }

        [HttpGet]
        [Route("{id}")]
        public ActionResult<List<ProdutoModel>> BuscarProdutoPorId(int id)
        {
            var produto = _context.Produto.Find(id);

            if( produto == null)
            {
                return NotFound("Registro não localizado!");
            }

            return Ok(produto);
        }

        [HttpPost]
        public ActionResult<List<ProdutoModel>> CriarProduto(ProdutoModel produtoModel)
        {
            if(produtoModel == null)
            {
                return BadRequest("Ocorreu um erro na solicitacão!");
            }

            _context.Produto.Add(produtoModel);
            _context.SaveChanges();

            return CreatedAtAction(nameof(BuscarProdutoPorId), new { id = produtoModel.Id }, produtoModel);
        }


        [HttpPut]
        [Route("{id}")]
        public ActionResult<List<ProdutoModel>> EditarProduto(ProdutoModel produtoModel, int id)
        {
            var produto = _context.Produto.Find(id);

            if(produto == null)
            {
                return NotFound("Produto não encontrado!");
            }

            produto.Nome = produtoModel.Nome;
            produto.Descricao = produtoModel.Descricao;
            produto.QuantidadeEstoque = produtoModel.QuantidadeEstoque;
            produto.CodigoDeBarras = produtoModel.CodigoDeBarras;
            produto.Marca = produtoModel.Marca;

            _context.Produto.Update(produto);
            _context.SaveChanges();

            return NoContent();
        }

        [HttpDelete]
        [Route("{id}")]
        public ActionResult<List<ProdutoModel>> DeletarProduto(int id)
        {
            var produto = _context.Produto.Find(id);

            if(produto == null)
            {
                return NotFound("Produto não localizado!");
            }

            _context.Produto.Remove(produto);
            _context.SaveChanges();

            return NoContent();
        }
    }
}
