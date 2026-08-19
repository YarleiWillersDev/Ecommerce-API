using ECommerce.Api.Models;

namespace ECommerce.Api.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {

        private readonly List<Produto> _produtos = new List<Produto>();

        public void Add(Produto produto)
        {
            _produtos.Add(produto);
        }

        public IEnumerable<Produto> GetAll()
        {
            return _produtos;
        }

        public Produto? GetById(long id)
        {
            return _produtos.FirstOrDefault(p => p.Id == id);
        }
    }
}
