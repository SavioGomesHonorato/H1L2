using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace H1L2.Validations
{
    public class CodigoProdutoAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            if (value is not string codigo)
            {
                return new ValidationResult(
                    "O código do produto deve ser informado."
                );
            }

            if (!Regex.IsMatch(codigo, @"^[A-Z]{3}-[0-9]{4}$"))
            {
                return new ValidationResult(
                    "O código deve seguir o formato AAA-1234."
                );
            }

            return ValidationResult.Success;
        }
    }
}