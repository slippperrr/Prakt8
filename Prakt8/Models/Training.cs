using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Prakt8.Models
{
    public class Training:INotifyPropertyChanged
    {
            private DateTime _date = DateTime.Today;
            private string _type = "Силовая";
            private int _durationMinutes = 30;
            private string _load = "";
            private string _description = "";

            public DateTime Date
            {
                get => _date;
                set { _date = value; OnPropertyChanged(); }
            }

            public string Type
            {
                get => _type;
                set { _type = value; OnPropertyChanged(); }
            }

            public int DurationMinutes
            {
                get => _durationMinutes;
                set
                {
                    _durationMinutes = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(DurationHoursText));
                }
            }

            public string Load
            {
                get => _load;
                set { _load = value; OnPropertyChanged(); }
            }

            public string Description
            {
                get => _description;
                set { _description = value; OnPropertyChanged(); }
            }

            public string DurationHoursText => $"{DurationMinutes / 60.0:0.##} ч";

            public string DateText => Date.ToString("dd.MM.yyyy");

            public event PropertyChangedEventHandler PropertyChanged;

            protected void OnPropertyChanged([CallerMemberName] string name = null)
                => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

            public Training Clone() => (Training)MemberwiseClone();
        }
    
}
