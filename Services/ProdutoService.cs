using ECommerce.Api.Models;
using ECommerce.Api.Models.Requests;
using ECommerce.Api.Repositories;

namespace ECommerce.Api.Services
{
    public class ProdutoService : IProdutoService
    {

        private readonly IProdutoRepository _produtoRepository;

        public ProdutoService(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository;
        }

        public Produto Criar(CriarProdutoRequest request)
        {
            if (request is null)
                throw new ArgumentNullException("O Produto não pode ser null");

            Produto produtoCriado = new Produto(
                request.Nome,
                request.Descricao,
                request.Preco,
                request.Estoque);

            _produtoRepository.Add(produtoCriado);

            return produtoCriado;
        }

        public IEnumerable<Produto> ObterTodos()
        {
            return _produtoRepository.GetAll();
        }
    }
}
