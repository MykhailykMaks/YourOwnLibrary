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
        string filename = "booktest.json";
        BookViewModel bookviewModel = new BookViewModel();
        public MainWindow()
        {
            InitializeComponent();
            DataContext = bookviewModel;
            bookviewModel.LoadBooksFromFileJson(filename);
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