using ECommerce.Api.Application.Produtos.Commands.AtualizarEstoque;
using ECommerce.Api.Application.Produtos.Commands.CriarProduto;
using ECommerce.Api.Application.Produtos.Queries.ObterProdutoPorId;
using ECommerce.Api.Application.Produtos.Querys.ListarTodosProdutos;
using ECommerce.Api.Models;
using ECommerce.Api.Models.Requests;
using ECommerce.Api.Services;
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

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Produto>>> ListarTodos()
        {
            var produtos = await _mediator.Send(new ListarTodosProdutosQuery());

            return Ok(produtos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Produto>> BuscarPeloId(long id)
        {
            var query = new ObterProdutoPorIdQuery { Id = id };

            var produto = await _mediator.Send(query);

            if (produto != null)
            {
                return NotFound("Nenhum produto encontrado");
            }

            return Ok(produto);
        }

        [HttpPatch("{id}/estoque")]
        public async Task<ActionResult<Produto>> AtualizarEstoque(long id, AtualizarEstoqueProdutoCommand command)
        {
            command.Id = id;

            var produto = await _mediator.Send(command);

            return Ok(produto);
        }
    }
}
