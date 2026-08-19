using ECommerce.Api.Models;
using MediatR;

namespace ECommerce.Api.Application.Produtos.Queries.ObterProdutoPorId
{
    public class ObterProdutoPorIdQuery : IRequest<Produto>
    {

        public long Id { get; set; }

    }
}
