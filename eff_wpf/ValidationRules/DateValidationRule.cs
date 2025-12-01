using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace eff_wpf.ValidationRules
{
    public class DateValidationRule : ValidationRule
    {

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (value is DateTime date)
            {
                return date < DateTime.Now
                    ? new ValidationResult(false, "Дата создания не может быть в прошлом")
                    : ValidationResult.ValidResult;
            }

            return new ValidationResult(false, "Некорректная дата");
        }
    }
}
