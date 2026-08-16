using ECommerce.Api.Models;
using ECommerce.Api.Models.Requests;

namespace ECommerce.Api.Services
{
    public interface IProdutoService
    {

        Produto Criar(CriarProdutoRequest request);
        IEnumerable<Produto> ObterTodos();

    }
}
