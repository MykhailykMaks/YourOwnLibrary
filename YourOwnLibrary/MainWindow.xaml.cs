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
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        BookManager bookManager = new BookManager();
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = bookManager;
            bookManager.LoadUsersFromFileJson("books.json");
            if (bookManager.Books.Count == 0)
            {
                bookManager.AddBook(new Book("1984", "Джордж Орвелл", 1949, "Антиутопія", true));
            }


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
        private void SearchTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (SearchTextBox.Text == "Пошук...")
            {
                SearchTextBox.Text = "";
                SearchTextBox.Foreground = Brushes.Black;
            }
        }

        private void SearchTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(SearchTextBox.Text))
            {
                SearchTextBox.Text = "Пошук...";
                SearchTextBox.Foreground = Brushes.Gray;
            }
        }
    }
}