using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace eff_wpf.ValidationRules
{
    public class EmailValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var email = value?.ToString();

            if (string.IsNullOrWhiteSpace(email))
                return new ValidationResult(false, "Email обязателен для заполнения");

            if (!email.Contains("@"))
                return new ValidationResult(false, "Email должен содержать символ @");

            return ValidationResult.ValidResult;
        }
    }
}
