using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YourOwnLibrary
{
    public interface IDialogService
    {
        void ShowMessage(string message);
        bool Confirm(string message, string caption);
        bool ShowAddBookDialog(BookEditorViewModel editorVM);
        bool ShowChangeBookDialog(BookEditorViewModel editorVM);
        void ShowBookInfo(Book book);
        void ShowHistory(HistoryViewModel historyVM);
        void Logout();
        void ShowAccountWindow(UserAccountViewModel accountVM);
        void ShowGoogleAuth(AuthViewModel authVM);
        void ShowFacebookAuth(AuthViewModel authVM);
        void ShowLoginWindow(AuthViewModel authVM);
        void ShowRegistrationWindow(AuthViewModel authVM);
    }
}
