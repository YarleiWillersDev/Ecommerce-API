using ECommerce.Api.Models;
using ECommerce.Api.Repositories;
using MediatR;

namespace ECommerce.Api.Application.Produtos.Querys.ListarTodosProdutos
{
    public class ListarTodosProdutosQueryHandler : IRequestHandler<ListarTodosProdutosQuery, IEnumerable<Produto>>
    {

        private readonly IProdutoRepository _produtoRepository;

        public ListarTodosProdutosQueryHandler(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public Task<IEnumerable<Produto>> Handle(ListarTodosProdutosQuery request, CancellationToken cancellationToken)
        { 
            return Task.FromResult(_produtoRepository.GetAll());
        }
    }
}
