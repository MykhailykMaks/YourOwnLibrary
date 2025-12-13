using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace YourOwnLibrary
{
    public class BookSortViewModel : INotifyPropertyChanged
    {
        public event Action OnSortChanged;

        public List<string> SortFields { get; } = new List<string>
        {
            "Назва", "Автор", "Рік видання", "Кількість сторінок","Оцінка"
        };

        private string _selectedSortField;
        public string SelectedSortField
        {
            get => _selectedSortField;
            set
            {
                if (_selectedSortField != value)
                {
                    _selectedSortField = value;
                    OnPropertyChanged();
                    OnSortChanged?.Invoke();
                }
            }
        }

        private bool _isDescending;
        public bool IsDescending
        {
            get => _isDescending;
            set
            {
                if (_isDescending != value)
                {
                    _isDescending = value;
                    OnPropertyChanged();
                    OnSortChanged?.Invoke();
                }
            }
        }

        public ICommand ToggleSortDirectionCommand { get; private set; }

        public BookSortViewModel()
        {
            SelectedSortField = "Назва";
            IsDescending = false;

            ToggleSortDirectionCommand = new RelayCommand(obj => IsDescending = !IsDescending);
        }
        public void Reset()
        {
            SelectedSortField = "Назва";
            IsDescending = false;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
