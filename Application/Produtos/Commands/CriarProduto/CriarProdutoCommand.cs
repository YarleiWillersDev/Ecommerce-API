using ECommerce.Api.Models;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.Application.Produtos.Commands.CriarProduto
{
    public class CriarProdutoCommand : IRequest<Produto>
    {

        [Required]
        public string Nome { get; set; } = null!;

        [Required]
        public string Descricao { get; set; } = null!;

        public decimal Preco {  get; set; }

        public int Estoque { get; set; }

        
    }
}
