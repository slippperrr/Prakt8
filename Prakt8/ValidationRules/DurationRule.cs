using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Prakt8.ValidationRules
{
    public class DurationRule : ValidationRule
    {
        public int MinMinutes { get; set; }
        public int MaxMinutes { get; set; }

        public DurationRule()
        {
            MinMinutes = 1;
            MaxMinutes = 1000;
        }

        public override ValidationResult Validate(object value, CultureInfo cultureInfo)
        {
            string input = (value ?? "").ToString().Trim();
            if (input.Length == 0)
                return new ValidationResult(false, "Продолжительность: обязательное поле");

            int minutes;
            if (!int.TryParse(input, out minutes))
                return new ValidationResult(false, "Продолжительность: введите целое число минут");

            if (minutes < MinMinutes || minutes > MaxMinutes)
                return new ValidationResult(false, string.Format("Продолжительность: от {0} до {1} минут", MinMinutes, MaxMinutes));

            return ValidationResult.ValidResult;
        }
    }
}
