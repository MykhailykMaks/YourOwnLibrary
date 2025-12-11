using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace YourOwnLibrary
{
    public class WpfDialogService : IDialogService
    {
        public void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }

        public bool Confirm(string message, string caption)
        {
            return MessageBox.Show(message, caption, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
        }

        public bool ShowAddBookDialog(BookEditorViewModel editorVM)
        {
            AddWindow win = new AddWindow();
            win.DataContext = editorVM;
            return win.ShowDialog() == true;
        }

        public bool ShowChangeBookDialog(BookEditorViewModel editorVM)
        {
            ChangeBookWindow win = new ChangeBookWindow();
            win.DataContext = editorVM;
            return win.ShowDialog() == true;
        }

        public void ShowBookInfo(Book book)
        {
            FullInfo win = new FullInfo();
            win.DataContext = book;
            win.ShowDialog();
        }

        public void ShowHistory(HistoryViewModel historyVM)
        {
            var existingWindow = Application.Current.Windows.OfType<HistoryWindow>().FirstOrDefault();
            if (existingWindow != null)
            {
                existingWindow.Activate();
                return;
            }
            HistoryWindow win = new HistoryWindow();
            win.DataContext = historyVM;
            win.Show();
        }

        public void Logout()
        {
            var accountWindow = Application.Current.Windows.OfType<UserAccountWindow>().FirstOrDefault();
            if (accountWindow != null)
            {
                accountWindow.Close();
            }
            MessageBox.Show("Ви успішно вийшли з системи.", "Вихід", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        public void ShowGoogleAuth(AuthViewModel authVM)
        {
            GoogleAuthWindow googleWindow = new GoogleAuthWindow(authVM);
            googleWindow.ShowDialog();
        }

        public void ShowFacebookAuth(AuthViewModel authVM)
        {
            FacebookAuthWindow facebookWindow = new FacebookAuthWindow(authVM);
            facebookWindow.ShowDialog();
        }
        public void ShowAccountWindow(UserAccountViewModel accountVM)
        {
            UserAccountWindow win = new UserAccountWindow();
            win.DataContext = accountVM;
            win.ShowDialog();
        }
        public void ShowLoginWindow(AuthViewModel authVM)
        {
            var existingWindow = Application.Current.Windows.OfType<LoginWindow>().FirstOrDefault();
            if (existingWindow != null)
            {
                existingWindow.Activate();
                return;
            }
            LoginWindow win = new LoginWindow(authVM);
            win.ShowDialog();
        }
        public void ShowRegistrationWindow(AuthViewModel authVM)
        { 
            var existingWindow = Application.Current.Windows.OfType<RegistrationWindow>().FirstOrDefault();
            if (existingWindow != null)
            {
                existingWindow.Activate();
                return;
            }
            RegistrationWindow win = new RegistrationWindow(authVM);
            win.Show();
        }
    }
}
