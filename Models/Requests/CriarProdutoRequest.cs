using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.Models.Requests
{
    public class CriarProdutoRequest
    {

        [Required]
        [StringLength(200)]
        public string Nome { get; set; } = null!;

        [Required]
        [StringLength(500)]
        public string Descricao { get; set; } = null!;

        [Required]
        public decimal Preco { get; set; }

        [Required]
        public int Estoque { get; set; }

    }
}
