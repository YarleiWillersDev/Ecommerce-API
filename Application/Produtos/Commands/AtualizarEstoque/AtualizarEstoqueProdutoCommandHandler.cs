using ECommerce.Api.Models;
using ECommerce.Api.Repositories;
using MediatR;

namespace ECommerce.Api.Application.Produtos.Commands.AtualizarEstoque
{
    public class AtualizarEstoqueProdutoCommandHandler : IRequestHandler<AtualizarEstoqueProdutoCommand, Produto>
    {

        private readonly IProdutoRepository _produtoRepository;

        public AtualizarEstoqueProdutoCommandHandler(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public Task<Produto> Handle(AtualizarEstoqueProdutoCommand request, CancellationToken cancellationToken)
        {
            var produto = _produtoRepository.GetById(request.Id);

            if (produto == null)
            {
                throw new KeyNotFoundException("Nenhum produto foi encontrado para o ID informado.");
            }

            produto.AtualizarEstoque(request.Quantidade);

            // Aqui se tivessemos um ORM teriamos que efetuar um save vindo do repository para atualizar o produto no banco

            return Task.FromResult(produto);
        }
    }
}
