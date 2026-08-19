using ECommerce.Api.Models;

namespace ECommerce.Api.Repositories
{
    public interface IProdutoRepository
    {

        void Add(Produto produto);
        IEnumerable<Produto> GetAll();
        Produto? GetById(long id);
    }
}
