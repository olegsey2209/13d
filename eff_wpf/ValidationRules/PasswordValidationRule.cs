using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace eff_wpf.ValidationRules
{
   public class PasswordValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var password = value?.ToString() ?? "";

            if (string.IsNullOrWhiteSpace(password))
                return new ValidationResult(false, "Пароль обязателен для заполнения");

            if (password.Length < 8)
                return new ValidationResult(false, "Пароль должен содержать минимум 8 символов");

            if (!password.Any(char.IsDigit))
                return new ValidationResult(false, "Пароль должен содержать цифры");

            if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
                return new ValidationResult(false, "Пароль должен содержать специальные символы");

            if (!password.Any(char.IsUpper))
                return new ValidationResult(false, "Пароль должен содержать заглавные буквы");

            if (!password.Any(char.IsLower))
                return new ValidationResult(false, "Пароль должен содержать строчные буквы");

            return ValidationResult.ValidResult;
        }
    }
}
