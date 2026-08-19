using ECommerce.Api.Models;
using ECommerce.Api.Repositories;
using MediatR;

namespace ECommerce.Api.Application.Produtos.Queries.ObterProdutoPorId
{
    public class ObterProdutoPorIdQueryHandler : IRequestHandler<ObterProdutoPorIdQuery, Produto?>
    {

        private readonly IProdutoRepository _produtoRepository;

        public ObterProdutoPorIdQueryHandler(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public Task<Produto?> Handle(ObterProdutoPorIdQuery request, CancellationToken cancellationToken)
        {
            return Task.FromResult(_produtoRepository.GetById(request.Id));
        }
    }
}
