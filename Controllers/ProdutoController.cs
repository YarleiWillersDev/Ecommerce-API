using ECommerce.Api.Models;
using ECommerce.Api.Models.Requests;
using ECommerce.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {

        private readonly IProdutoService _produtoService;

        public ProdutoController(IProdutoService produtoService)
        {
            _produtoService = produtoService;
        }

        [HttpPost]
        public ActionResult<Produto> Criar(CriarProdutoRequest request)
        {
            if (request is null)
                throw new ArgumentNullException("É obrigatório informar um produto");

            return _produtoService.Criar(request);
        }

        [HttpGet]
        public ActionResult<IEnumerable<Produto>> ObterTodos()
        {
            return Ok(_produtoService.ObterTodos());
        }
    }
}
