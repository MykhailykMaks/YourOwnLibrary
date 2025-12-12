using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace YourOwnLibrary
{
    public class SessionService
    {
        private const string DefaultBookPath = "default_books.json";
        private const string DefaultHistoryPath = "default_history.json";
        public string GetBookPath(User? currentUser)
        {
            if (currentUser != null && !string.IsNullOrEmpty(currentUser.pathtobooks))
            {
                return currentUser.pathtobooks;
            }
            return DefaultBookPath;
        }
        public string GetHistoryPath(User? currentUser)
        {
            if (currentUser != null && !string.IsNullOrEmpty(currentUser.pathtobookhistory))
            {
                return currentUser.pathtobookhistory;
            }
            return DefaultHistoryPath;
        }
        public void CleanUpGuestSession()
        {
            try
            {
                if (File.Exists(DefaultBookPath)) File.Delete(DefaultBookPath);
                if (File.Exists(DefaultHistoryPath)) File.Delete(DefaultHistoryPath);
            }
            catch (Exception)
            {
            }
        }
    }
}
