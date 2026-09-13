using System.ComponentModel.DataAnnotations;
using H1L2.Validations;

namespace H1L2.Models
{
    public class Aluno
    {
        [Required(ErrorMessage = "O nome é obrigatório.")]
        [StringLength(100, MinimumLength = 3,
            ErrorMessage = "O nome deve ter entre 3 e 100 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [Required(ErrorMessage = "O RA é obrigatório.")]
        [Ra]
        public string Ra { get; set; } = string.Empty;

        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "O CPF é obrigatório.")]
        [RegularExpression(
            @"^\d{11}$",
            ErrorMessage = "O CPF deve conter exatamente 11 números."
        )]
        public string Cpf { get; set; } = string.Empty;

        public bool Ativo { get; set; }
    }
}