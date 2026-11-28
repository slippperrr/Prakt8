using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Prakt8.ValidationRules
{
    public class NotEmptyRule : ValidationRule
    {
        public string FieldName { get; set; }

        public NotEmptyRule()
        {
            FieldName = "Поле";
        }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string input = (value ?? "").ToString().Trim();
            if (input.Length == 0)
                return new ValidationResult(false, FieldName + ": обязательное поле");
            return ValidationResult.ValidResult;
        }
    }
}
