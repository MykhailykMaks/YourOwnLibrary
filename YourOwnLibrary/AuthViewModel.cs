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

        private string _username;
        private string _email;
        private string _password;
        private int _age;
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

        public int Age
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

        public event EventHandler LoginWindowRequested;
        public event EventHandler RegisterWindowRequested;
        public event EventHandler GoogleAuthRequested;
        public event EventHandler FacebookAuthRequested;

        public ICommand RegisterCommand { get; }
        public ICommand NavigateToLoginCommand { get; }
        public ICommand NavigateToRegisterCommand { get; }
        public ICommand PerformLoginCommand { get; }
        public ICommand GoogleLoginCommand { get; }
        public ICommand FacebookLoginCommand { get; }
        public ICommand TogglePasswordCommand { get; }
        public ICommand GoogleAuthCommand { get; private set; }
        public ICommand FacebookAuthCommand { get; private set; }
        public ICommand CloseWindowCommand { get; private set; }

        public AuthViewModel()
        {
            _dialogService = new WpfDialogService();
            RegisterCommand = new RelayCommand(ExecuteRegister, CanExecuteRegister);
            GoogleAuthCommand = new RelayCommand(OpenGoogleAuth);
            FacebookAuthCommand = new RelayCommand(OpenFacebookAuth);
            CloseWindowCommand = new RelayCommand(CloseWindow);
            NavigateToLoginCommand = new RelayCommand(NavigateToLogin);
            PerformLoginCommand = new RelayCommand(ExecuteLogin);
            NavigateToRegisterCommand = new RelayCommand(NavigateToRegister);
          

            TogglePasswordCommand = new RelayCommand(p => IsPasswordVisible = !IsPasswordVisible);
        }
        private void NavigateToLogin(object parameter)
        {
            LoginWindow loginWin = new LoginWindow();

            loginWin.Show();
            if (parameter is Window currentWindow)
            {
                currentWindow.Close();
            }
        }
        private bool CanExecuteRegister(object parameter)
        {
            return !string.IsNullOrWhiteSpace(Username) &&
            !string.IsNullOrWhiteSpace(Email) && 
            !string.IsNullOrWhiteSpace(Password) &&
            !string.IsNullOrWhiteSpace(Gender);
        }

        private void ExecuteRegister(object parameter)
        {
            if (!IsValidEmail(Email))
            {
                MessageBox.Show("Invalid email format!", "Registration Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (_userManager.Users.ContainsKey(Username.ToLower()))
            {
                MessageBox.Show("Username already exists!", "Registration Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (Age < 6 || Age > 120)
            {
                MessageBox.Show("Unrealistic age! Please enter a valid age.", "Registration Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string salt = UserManager.GenerateSalt();
            string hashedPassword = UserManager.HashPassword(Password, salt);

            var newUser = new User(Username, hashedPassword, Email, Age, Gender)
            {
                Salt = salt
            };
            newUser.pathtobooks = $"{Username}_books.json";
            newUser.pathtobookhistory = $"{Username}_history.json";

            _userManager.AddUser(newUser);
            _userManager.SaveUsersToFileJson();


            MessageBox.Show("Registration successful! You can sign in.", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            MainWindow mainWin = new MainWindow(newUser);
            mainWin.Show();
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
                User currentUser = _userManager.Users[Username.ToLower()];
                MessageBox.Show($"Welcome, {Username}!");
                MainWindow mainWin = new MainWindow(currentUser);
                mainWin.Show();
                if (parameter is Window currentWindow)
                {
                    currentWindow.Close();
                }
                foreach (Window win in Application.Current.Windows)
                {
                    if (win != mainWin) win.Close();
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
        private void NavigateToRegister(object parameter)
        {
            RegistrationWindow regWindow = new RegistrationWindow();
            regWindow.Show();
            if (parameter is Window currentWindow)
            {
                currentWindow.Close();
            }
        }
        private void OpenGoogleAuth(object parameter)
        {
            _dialogService.ShowGoogleAuth(this);
        }
        private void CloseWindow(object parameter)
        {
            if (parameter is Window window)
            {
                window.Close();
            }
        }
        private void OpenFacebookAuth(object parameter)
        {
            _dialogService.ShowFacebookAuth(this);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}