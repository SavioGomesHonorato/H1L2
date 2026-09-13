using System.ComponentModel.DataAnnotations;
using H1L2.Validations;

namespace H1L2.Models
{
    public class Produto
    {
        [Required(ErrorMessage = "A descrição é obrigatória.")]
        [StringLength(200,
            ErrorMessage = "A descrição pode ter no máximo 200 caracteres.")]
        public string Descricao { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue,
            ErrorMessage = "O preço deve ser maior que zero.")]
        public decimal Preco { get; set; }

        [Range(0, int.MaxValue,
            ErrorMessage = "O estoque não pode ser negativo.")]
        public int Estoque { get; set; }

        [Required(ErrorMessage = "O código do produto é obrigatório.")]
        [CodigoProduto]
        public string CodigoProduto { get; set; } = string.Empty;
    }
}