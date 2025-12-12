using System.Configuration;
using System.Data;
using System.Windows;
using System.IO;

namespace YourOwnLibrary
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnExit(ExitEventArgs e)
        {
            try
            {
                if (File.Exists("default_books.json")) File.Delete("default_books.json");
                if (File.Exists("default_history.json")) File.Delete("default_history.json");
            }
            catch
            {
                
            }

            base.OnExit(e);
        }
    }

}
