using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace eff_wpf.ValidationRules
{
    public class MinLengthValidationRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var str = value?.ToString() ?? "";
            return str.Length < 5
                ? new ValidationResult(false, "Минимум 5 символов")
                : ValidationResult.ValidResult;
        }
    }
}
