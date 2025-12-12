using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace YourOwnLibrary
{
 
    public partial class MainWindow : Window
    {

        public MainWindow() : this(null)
        {
        }
        public MainWindow(User user = null)
        {
            InitializeComponent();
            if (System.IO.File.Exists("default_books.json"))
                System.IO.File.Delete("default_books.json");

            if (System.IO.File.Exists("default_history.json"))
                System.IO.File.Delete("default_history.json");
            UserService userService = new UserService();
            string bookPath = "default_books.json";
            string historyPath = "default_history.json";

            if (user != null)
            {
                userService.Login(user);

                if (!string.IsNullOrEmpty(user.pathtobooks))
                {
                    bookPath = user.pathtobooks;
                }

                if (!string.IsNullOrEmpty(user.pathtobookhistory))
                {
                    historyPath = user.pathtobookhistory;
                }
            }
            var viewModel = new BookViewModel(bookPath, historyPath, userService);
            this.DataContext = viewModel;
        }
        private void SideMenu_Click(object sender, RoutedEventArgs e)
        {
            if (SideMenuColumn.Width.Value > 0)
            {
                SideMenuColumn.Width = new GridLength(0);
            }
            else
            {
                SideMenuColumn.Width = new GridLength(200);
            }
        }

    }
}