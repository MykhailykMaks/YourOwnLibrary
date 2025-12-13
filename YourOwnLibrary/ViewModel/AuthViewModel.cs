using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace YourOwnLibrary
{
    public class AuthViewModel : INotifyPropertyChanged
    {
        private readonly IDialogService _dialogService;
        private readonly UserManager _userManager = new UserManager();
        private readonly UserService _userService;

        private string _username;
        private string _email;
        private string _password;
        private int? _age;
        private string _gender;

        private bool _isPasswordVisible;

        public bool IsPasswordVisible
        {
            get => _isPasswordVisible;
            set
            {
                _isPasswordVisible = value;
                OnPropertyChanged(nameof(IsPasswordVisible));
                OnPropertyChanged(nameof(PasswordVisibility));
                OnPropertyChanged(nameof(TextBoxVisibility));
            }
        }

        public Visibility PasswordVisibility => IsPasswordVisible ? Visibility.Collapsed : Visibility.Visible;
        public Visibility TextBoxVisibility => IsPasswordVisible ? Visibility.Visible : Visibility.Collapsed;

        public string Username
        {
            get => _username;
            set { _username = value; OnPropertyChanged(nameof(Username)); }
        }

        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(nameof(Email)); }
        }

        public int? Age
        {
            get => _age;
            set { _age = value; OnPropertyChanged(nameof(Age)); }
        }

        public string Gender
        {
            get => _gender;
            set { _gender = value; OnPropertyChanged(nameof(Gender)); }
        }

        public string Password
        {
            get => _password;
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged(nameof(Password));
                }
            }
        }

        public ICommand RegisterCommand { get; }
        public ICommand NavigateToLoginCommand { get; }
        public ICommand NavigateToRegisterCommand { get; }
        public ICommand PerformLoginCommand { get; }
        public ICommand TogglePasswordCommand { get; }
        public ICommand GoogleAuthCommand { get; private set; }
        public ICommand FacebookAuthCommand { get; private set; }
        public ICommand CloseWindowCommand { get; private set; }

        public AuthViewModel(UserService userService, IDialogService dialogService)
        {
            _userService = userService;
            _dialogService = dialogService;
            RegisterCommand = new RelayCommand(ExecuteRegister, CanExecuteRegister);
            GoogleAuthCommand = new RelayCommand(OpenGoogleAuth);
            FacebookAuthCommand = new RelayCommand(OpenFacebookAuth);
            CloseWindowCommand = new RelayCommand(CloseWindow);
            PerformLoginCommand = new RelayCommand(ExecuteLogin);
            TogglePasswordCommand = new RelayCommand(p => IsPasswordVisible = !IsPasswordVisible);
        }

        

        private bool CanExecuteRegister(object parameter)
        {
            return !string.IsNullOrWhiteSpace(Username) &&
                   !string.IsNullOrWhiteSpace(Email) &&
                   !string.IsNullOrWhiteSpace(Password) &&
                   !string.IsNullOrWhiteSpace(Gender) &&
                   Age != null;
        }

        private void ExecuteRegister(object parameter)
        {
            if (Email.Count(c => c == '@') > 1 || Email.Count(c => c == '.') > 1)
            {
                MessageBox.Show("Email не повинен містити більше одного символу '@' або '.'!",
                                "Registration Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (!IsValidEmail(Email))
            {
                MessageBox.Show("Invalid email format!", "Registration Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if(Password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long!", "Registration Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_userManager.Users.ContainsKey(Username))
            {
                MessageBox.Show("Username already exists!", "Registration Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if ( Age == null ||Age < 6 || Age > 120)
            {
                MessageBox.Show("Unrealistic age!", "Registration Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            string salt = UserManager.GenerateSalt();
            string hashedPassword = UserManager.HashPassword(Password, salt);

            var newUser = new User(Username, hashedPassword, Email, Age.Value, Gender)
            {
                Salt = salt
            };
            newUser.pathtobooks = $"{Username}_books.json";
            newUser.pathtobookhistory = $"{Username}_history.json";
            _userManager.AddUser(newUser);
            _userManager.SaveUsersToFileJson();

            MessageBox.Show("Registration successful!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            _userService.Login(newUser);


            if (parameter is Window currentWindow)
            {
                currentWindow.Close();
            }
        }

        private void ExecuteLogin(object parameter)
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("Enter username and password!", "Login Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_userManager.CheckCredentials(Username, Password))
            {
                User currentUser = _userManager.Users[Username];

                MessageBox.Show($"Welcome, {Username}!");

                _userService.Login(currentUser);

                if (parameter is Window currentWindow)
                {
                    currentWindow.Close();
                }
                foreach (Window win in Application.Current.Windows.Cast<Window>().ToList())
                {
                    if (win is not MainWindow && win != parameter)
                    {
                        win.Close();
                    }
                }
            }
            else
            {
                MessageBox.Show("Invalid username or password!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        

        private void OpenGoogleAuth(object parameter)
        {
            _dialogService.ShowGoogleAuth(this);
        }

        private void OpenFacebookAuth(object parameter)
        {
            _dialogService.ShowFacebookAuth(this);
        }

        private void CloseWindow(object parameter)
        {
            if (parameter is Window window)
            {
                window.Close();
            }
        }

        

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}