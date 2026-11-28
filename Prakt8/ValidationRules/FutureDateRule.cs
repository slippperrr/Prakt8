using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Prakt8.ValidationRules
{
    public class FutureDateRule : ValidationRule
    {
        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            if (!(value is DateTime))
                return new ValidationResult(false, "Дата не выбрана");

            DateTime date = (DateTime)value;
            if (date.Date > DateTime.Today)
                return new ValidationResult(false, "Дата тренировки не может быть из будущего");

            return ValidationResult.ValidResult;
        }
    }
}


