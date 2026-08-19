using ECommerce.Api.Models;
using MediatR;

namespace ECommerce.Api.Application.Produtos.Querys.ListarTodosProdutos
{
    public class ListarTodosProdutosQuery : IRequest<IEnumerable<Produto>>
    {

    }
}
