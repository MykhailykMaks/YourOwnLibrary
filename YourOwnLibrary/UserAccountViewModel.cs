using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace YourOwnLibrary
{
    public class UserAccountViewModel : INotifyPropertyChanged
    {
        private readonly UserService _userService;
        private readonly IDialogService _dialogService;
        public bool IsLoggedIn => _userService.IsLoggedIn;
        public bool IsNotLoggedIn => !_userService.IsLoggedIn;
        public string UserName => _userService.CurrentUser?.Username;

        public ICommand OpenLoginCommand { get; }
        public ICommand OpenRegisterCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand CloseCommand { get; }

        public UserAccountViewModel(UserService userService, IDialogService dialogService)
        {
            _userService = userService;
            _dialogService = dialogService;

            _userService.PropertyChanged += (s, e) =>
            {
                OnPropertyChanged(nameof(IsLoggedIn));
                OnPropertyChanged(nameof(IsNotLoggedIn));
                OnPropertyChanged(nameof(UserName));
            };

            OpenLoginCommand = new RelayCommand(OpenLogin);
            OpenRegisterCommand = new RelayCommand(OpenRegister);
            LogoutCommand = new RelayCommand(Logout);
            CloseCommand = new RelayCommand(Close);
        }

        private void OpenLogin(object obj)
        {
            var authVM = new AuthViewModel(_userService, _dialogService);
            _dialogService.ShowLoginWindow(authVM);
            if (obj is Window w) w.Close();
        }

        private void OpenRegister(object obj)
        {
            var authVM = new AuthViewModel(_userService, _dialogService);
            _dialogService.ShowRegistrationWindow(authVM);
            if (obj is Window w) w.Close();
        }
        private void Logout(object obj)
        {
            _userService.Logout();
            _dialogService.Logout();
        }

        private void Close(object obj)
        {
            if (obj is System.Windows.Window w) w.Close();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
