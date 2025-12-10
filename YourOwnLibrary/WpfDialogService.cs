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

        public void ShowHistory(BookViewModel mainVM)
        {
            HistoryWindow win = new HistoryWindow();
            win.DataContext = mainVM;
            win.ShowDialog();
        }

        public void Logout()
        {
            RegistrationWindow regWindow = new RegistrationWindow();
            regWindow.Show();

            foreach (Window window in Application.Current.Windows)
            {
                if (window != regWindow)
                {
                    window.Close();
                }
            }
        }
    }
}
