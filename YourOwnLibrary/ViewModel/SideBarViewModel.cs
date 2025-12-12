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
    public class SideBarViewModel : INotifyPropertyChanged
    {
        private readonly UserService _userService;
        private readonly IDialogService _dialogService;
        private readonly HistoryViewModel _historyVM;

        private bool _isMenuVisible = true;

        public bool IsMenuVisible
        {
            get => _isMenuVisible;
            set { _isMenuVisible = value; OnPropertyChanged(); }
        }
        public string CurrentUserNameDisplay
        {
            get
            {
                if (_userService.IsLoggedIn && _userService.CurrentUser != null)
                {
                    return _userService.CurrentUser.Username;
                }
                return "ГІСТЬ";
            }
        }

        public ICommand ToggleMenuCommand { get; }
        public ICommand OpenAccountCommand { get; }
        public ICommand ShowHistoryWindowCommand { get; }

        public SideBarViewModel(UserService userService, IDialogService dialogService, HistoryViewModel historyVM)
        {
            _userService = userService;
            _dialogService = dialogService;
            _historyVM = historyVM;

            ToggleMenuCommand = new RelayCommand(obj => IsMenuVisible = !IsMenuVisible);

            OpenAccountCommand = new RelayCommand(obj =>
            {
                var accountVM = new UserAccountViewModel(_userService, _dialogService);
                _dialogService.ShowAccountWindow(accountVM);
            });

            ShowHistoryWindowCommand = new RelayCommand(obj => _dialogService.ShowHistory(_historyVM));
            _userService.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(UserService.CurrentUser) ||
                    e.PropertyName == nameof(UserService.IsLoggedIn))
                {
                    OnPropertyChanged(nameof(CurrentUserNameDisplay));
                }
            };
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
