using ECommerce.Api.Models;
using ECommerce.Api.Repositories;
using MediatR;

namespace ECommerce.Api.Application.Produtos.Commands.CriarProduto
{
    public class CriarProdutoCommandHandler : IRequestHandler<CriarProdutoCommand, Produto>
    {

        private readonly IProdutoRepository _produtoRepository;

        public CriarProdutoCommandHandler(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public Task<Produto> Handle(CriarProdutoCommand command, CancellationToken cancellationToken)
        {
            Produto produtoCriado = new Produto(
                command.Nome,
                command.Descricao,
                command.Preco,
                command.Estoque
                );

            _produtoRepository.Add(produtoCriado);

            return Task.FromResult(produtoCriado);
        }

    }
}
