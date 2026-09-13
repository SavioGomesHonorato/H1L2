using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace H1L2.Validations
{
    public class RaAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            if (value is not string ra)
            {
                return new ValidationResult("O RA deve ser informado.");
            }

            if (!Regex.IsMatch(ra, @"^RA[0-9]{6}$"))
            {
                return new ValidationResult(
                    "O RA deve começar com RA seguido de 6 números."
                );
            }

            return ValidationResult.Success;
        }
    }
}