using ECommerce.Api.Application.Produtos.Commands.CriarProduto;
using ECommerce.Api.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {

        private readonly IMediator _mediator;

        public ProdutoController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<ActionResult<Produto>> Criar(CriarProdutoCommand command)
        {
            var produto = await _mediator.Send(command);

            return Ok(produto);
        }
    }
}
