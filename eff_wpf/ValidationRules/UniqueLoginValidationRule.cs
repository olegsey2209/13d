using eff_wpf.Service;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace eff_wpf.ValidationRules
{
    public class UniqueLoginValidationRule : ValidationRule
    {
        private UsersService _service = new UsersService();
        public int CurrentUserId { get; set; }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            var login = value?.ToString();

            if (string.IsNullOrWhiteSpace(login))
                return ValidationResult.ValidResult;

            return _service.IsLoginUnique(login, CurrentUserId == 0 ? null : CurrentUserId)
                ? ValidationResult.ValidResult
                : new ValidationResult(false, "Пользователь с таким логином уже существует");
        }
    }
}
