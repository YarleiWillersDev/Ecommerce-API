namespace ECommerce.Api.Models
{
    public class Produto
    {

        public long Id { get; private set; }
        public string Nome { get; private set; } = null!;
        public string Descricao { get; private set; } = null!;
        public decimal Preco { get; private set; }
        public int Estoque { get; private set;  }

        private Produto() { }

        public Produto(string nome, string descricao, decimal preco, int estoque)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentNullException("O Nome deve é obrigatório");
            if (string.IsNullOrWhiteSpace(descricao))
                throw new ArgumentNullException("A Descrição é obrigatória");
            if (preco <= 0)
                throw new ArgumentException("O Preço não pode ser menor ou igual a 0");
            if (estoque < 0)
                throw new ArgumentException("O Estoque não pode ser negativo");

            Id = ProdutoGeraId.GerarProximoId();
            Nome = nome;
            Descricao = descricao;
            Preco = preco;
            Estoque = estoque;
        }

        public void AtualizarEstoque(int quantidade)
        {
            if (Estoque + quantidade < 0)
                throw new InvalidOperationException("O estoque não pode ser atualizado pois ficará com valor negativo.");

            Estoque += quantidade;
        }
    }
}
    
