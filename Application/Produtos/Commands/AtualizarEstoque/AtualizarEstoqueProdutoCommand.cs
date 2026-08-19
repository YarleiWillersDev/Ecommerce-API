using ECommerce.Api.Models;
using MediatR;

namespace ECommerce.Api.Application.Produtos.Commands.AtualizarEstoque
{
    public class AtualizarEstoqueProdutoCommand : IRequest<Produto>
    {
        public int Quantidade { get; set; }

        public long Id { get; set; }
    }
}
