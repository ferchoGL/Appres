using System.ComponentModel.DataAnnotations;

namespace Appres.Validations
{
    public class LetraCapitalAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value == null || string.IsNullOrEmpty(value.ToString()))
            {
                return ValidationResult.Success;
            }

            var letraCapital = value.ToString()[0].ToString();

            if (letraCapital != letraCapital.ToUpper())
            {
                return new ValidationResult("La primera letra debe de ser mayúscula");
            }

            return ValidationResult.Success;
        }
    }
}
