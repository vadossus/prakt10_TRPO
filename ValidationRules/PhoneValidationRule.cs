using System.Globalization;
using System.Windows.Controls;

namespace PacientApp1.ValidationRules
{
    public class PhoneValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var input = (value ?? "").ToString().Trim();

            if (string.IsNullOrEmpty(input))
            {
                return new ValidationResult(false, "Номер телефона обязателен");
            }

            string digitsOnly = new string(input.Where(char.IsDigit).ToArray());

            if (digitsOnly.Length != 11 && digitsOnly.Length != 10)
            {
                return new ValidationResult(false, "Номер телефона должен содержать 10 или 11 цифр");
            }

            if (digitsOnly.Length == 11 && !(digitsOnly.StartsWith("7") || digitsOnly.StartsWith("8")))
            {
                return new ValidationResult(false, "Номер должен начинаться с 7 или 8");
            }

            return ValidationResult.ValidResult;
        }
    }
}