using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Data;   

namespace YourOwnLibrary
{
    public class BookViewModel : INotifyPropertyChanged
    {
        public string filepath;
        public string historyFilePath;
        private HashSet<string> _selectedGenres = new HashSet<string>();
        private ObservableCollection<Book> _books;
        private Book _currentBook;
        public ObservableCollection<Book> HistoryLogs { get; set; }
 
        private bool _isMenuVisible = true;
       
        public ObservableCollection<GenreItem> GenreFilters { get; set; }


        [JsonIgnore]
        public ICommand ShowHistoryWindowCommand { get; private set; }

        public ICollectionView BooksView { get; private set; }
        [JsonIgnore]
        public ICommand AddButtonCommand { get; private set; }
        [JsonIgnore]
        public ICommand CheckButtonCommand { get; private set; }
        [JsonIgnore]
        public ICommand DeleteButtonCommand { get; private set; }
        [JsonIgnore]
        public ICommand ChangeButtonCommand { get; private set; }
        [JsonIgnore]
        public ICommand ShowFeaturedCommand { get; private set; }
        [JsonIgnore]
        public ICommand ShowAllCommand { get; private set; }
        [JsonIgnore]
        public ICommand FilterCommand { get; private set; }
        [JsonIgnore]
        public ICommand ResetFiltersCommand { get; private set; }
        [JsonIgnore]
        public ICommand ToggleMenuCommand { get; private set; }
        [JsonIgnore]
        public ICommand LogoutCommand { get; private set; }
        private string _searchText;
        private string _currentFilterMode = "All"; 
        private string _selectedCategory = null;
        public string searchText
        {
            get { return _searchText; }
            set
            {
                _searchText = value;
                OnPropertyChanged();
                BooksView.Refresh();
            }
        }
        public bool isMenuVisible
        {
            get => _isMenuVisible;
            set { _isMenuVisible = value; OnPropertyChanged(); }
        }
        public BookViewModel(string userBookPath, string userHistoryPath)
        {
            this.filepath = userBookPath;
            this.historyFilePath = userHistoryPath;
            books = new ObservableCollection<Book>();
            HistoryLogs = new ObservableCollection<Book>();
            GenreFilters = new ObservableCollection<GenreItem>
        {
            new GenreItem("Фентезі"),
            new GenreItem("Роман"),
            new GenreItem("Детектив"),
            new GenreItem("Новела"),
            new GenreItem("Повість"),
        };
            AddButtonCommand = new RelayCommand(AddButton);
            ChangeButtonCommand = new RelayCommand(ChangeButton, CanChangeButton);
            CheckButtonCommand = new RelayCommand(CheckButton, CanCheckButton);
            DeleteButtonCommand = new RelayCommand(DeleteButton, CanDeleteButton);

            ShowFeaturedCommand = new RelayCommand(ShowFeatured);
            ShowAllCommand = new RelayCommand(ShowAll);

            ShowHistoryWindowCommand = new RelayCommand(OpenHistoryWindow);
            FilterCommand = new RelayCommand(obj => BooksView.Refresh());
            ResetFiltersCommand = new RelayCommand(ResetFilters);
            ToggleMenuCommand = new RelayCommand(obj => isMenuVisible = !isMenuVisible);
            BooksView = CollectionViewSource.GetDefaultView(books);
            BooksView.Filter = MainFilter;
            LogoutCommand = new RelayCommand(Logout);
            LoadBooksFromFileJson(filepath);
            LoadHistory();
        }
        //public BookViewModel()
        //{
        //    books = new ObservableCollection<Book>();
        //    BooksView = CollectionViewSource.GetDefaultView(books);
        //    BooksView.Filter = MainFilter;
        //    AddButtonCommand = new RelayCommand(AddButton);
        //    ChangeButtonCommand = new RelayCommand(ChangeButton, CanChangeButton);
        //    CheckButtonCommand = new RelayCommand(CheckButton, CanCheckButton);
        //    DeleteButtonCommand = new RelayCommand(DeleteButton, CanDeleteButton);
        //    ShowFeaturedCommand = new RelayCommand(ShowFeatured);
        //    ShowAllCommand = new RelayCommand(ShowAll);
        //    HistoryLogs = new ObservableCollection<Book>();
        //    ShowHistoryWindowCommand = new RelayCommand(OpenHistoryWindow);
        //    FilterCommand = new RelayCommand(obj => BooksView.Refresh());
        //    ResetFiltersCommand = new RelayCommand(ResetFilters);
        //    RegisterButtonCommand = new RelayCommand(Register);
        //    ToggleMenuCommand = new RelayCommand(obj => isMenuVisible = !isMenuVisible);
        //    GenreFilters = new ObservableCollection<GenreItem>
        //{
        //    new GenreItem("Фентезі"),
        //    new GenreItem("Роман"),
        //    new GenreItem("Детектив"),
        //    new GenreItem("Новела"),
        //    new GenreItem("Повість"),
           
        //};
        //    BooksView = CollectionViewSource.GetDefaultView(books);
        //    BooksView.Filter = MainFilter;
        //    LoadHistory();
        //}

      

        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<Book> books
        {
            get { return _books; }
            set
            {
                _books = value;
                OnPropertyChanged();
            }
        }
        public Book currentBook
        {
            get { return _currentBook; }
            set
            {
                _currentBook = value;
                OnPropertyChanged();
            }
        }
        
        public void SaveBooksToFileJson(string filePath)
        {
            var json = JsonSerializer.Serialize(books);
            File.WriteAllText(filePath, json);
        }

        public void LoadBooksFromFileJson(string filePath)
        {
            if (File.Exists(filePath))
            {
                var json = File.ReadAllText(filePath);
                var loadedBooks = JsonSerializer.Deserialize<ObservableCollection<Book>>(json);

                if (loadedBooks != null)
                {
                    books.Clear();
                    foreach (var item in loadedBooks)
                    {
                        books.Add(item);
                    }
                }
            }
        }

        public void AddBook()
        {
            books.Add(currentBook);
            
        }

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private void AddButton(object obj)
        {
            Book newBook = new Book();
            var bookadd = new BookEditorViewModel();
            AddWindow addWindow = new AddWindow();
            addWindow.DataContext = bookadd;
            if (addWindow.ShowDialog() == true)
            {
                currentBook = bookadd.currentBook;
                AddBook();
                SaveBooksToFileJson(filepath);
            }


        }
        private bool CanCheckButton(object parameter)
        {
            return parameter is Book || currentBook != null;
        }

        private void CheckButton(object parameter)
        {
            var checkedBook = currentBook;
            if (checkedBook != null)
            {
                FullInfo infoWindow = new FullInfo();
                infoWindow.DataContext = checkedBook;
                infoWindow.ShowDialog();
                SaveBooksToFileJson(filepath);
                AddToHistory(checkedBook);
            }
        }
        private bool CanDeleteButton(object parameter)
        {
            if (currentBook == null)
            {
                return false;
            }
            return true;
        }
        private void DeleteButton(object parameter)
        {
            var selectedItems = parameter as System.Collections.IList;

            if (selectedItems == null || selectedItems.Count == 0)
            {
                MessageBox.Show("Будь ласка, виберіть хоча б одну заявку для видалення.", "Увага");
                return;
            }
            string message = $"Ви точно хочете видалити {selectedItems.Count} заявок?";
            var result = MessageBox.Show(message, "Підтвердження видалення", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                var itemsToDelete = selectedItems.Cast<Book>().ToList();
                foreach (var book in itemsToDelete)
                {
                    books.Remove(book);
                }
                SaveBooksToFileJson(filepath);
            }
        }
        private bool CanChangeButton(object parameter)
        {
            if (parameter is System.Collections.IList selectedItems)
            {
                return selectedItems.Count == 1;
            }

            if (parameter is Book)
            {
                return true;
            }

            return false;
        }
        private void ChangeButton(object parameter)
        {
            var booktochange = new BookEditorViewModel(currentBook);
            if (booktochange != null)
            {
                AddWindow checkedwindow = new AddWindow();
                checkedwindow.DataContext = booktochange;
                if (checkedwindow.ShowDialog() == true)
                {
                    SaveBooksToFileJson(filepath);
                }
            }
        }
        public void AddToHistory(Book book)
        {
            var existingBook = HistoryLogs.FirstOrDefault(b => b.title == book.title && b.author == book.author);
            if (existingBook != null)
            {
                HistoryLogs.Remove(existingBook);
            }
            HistoryLogs.Insert(0, book);
            if (HistoryLogs.Count > 20)
            {
                HistoryLogs.RemoveAt(HistoryLogs.Count - 1);
            }

            SaveHistory();
        }

        private void OpenHistoryWindow(object obj)
        {
            HistoryWindow historyWin = new HistoryWindow();
            historyWin.DataContext = this;
            historyWin.ShowDialog();
        }

        private void SaveHistory()
        {
            var json = JsonSerializer.Serialize(HistoryLogs);
            File.WriteAllText(historyFilePath, json);
        }

        private void LoadHistory()
        {
            if (File.Exists(historyFilePath))
            {
                var json = File.ReadAllText(historyFilePath);
                var loaded = JsonSerializer.Deserialize<ObservableCollection<Book>>(json);

                if (loaded != null)
                {
                    HistoryLogs.Clear();
                    foreach (var item in loaded) HistoryLogs.Add(item);
                }
            }
        }
        private void ApplyCategoryFilter(object parameter)
        {
            if (parameter is string genre)
            {
                if (genre == "All")
                {
                    _selectedGenres.Clear();
                }
                else
                {
                    
                    if (_selectedGenres.Contains(genre))
                    {
                        _selectedGenres.Remove(genre);
                    }
                    else
                    {
                        _selectedGenres.Add(genre);
                    }
                }
               
                BooksView.Refresh();
            }
        }
        private bool MainFilter(object obj)
        {
            if (obj is not Book book) return false;
            bool matchesSearch = true;
            if (!string.IsNullOrWhiteSpace(searchText) && searchText != "Пошук...")
            {
                matchesSearch = book.title.Contains(searchText, StringComparison.OrdinalIgnoreCase);
            }
            bool matchesMode = true;
            if (_currentFilterMode == "Featured")
            {
                matchesMode = book.featured;
            }
            bool matchesGenre = true;
            var selectedGenres = GenreFilters.Where(g => g.isSelected).Select(g => g.Name).ToList();
            if (selectedGenres.Count > 0)
            {
                matchesGenre = selectedGenres.Contains(book.genre);
            }
            return matchesSearch && matchesMode && matchesGenre;
        }

        private void ShowAll(object obj)
        {
            _currentFilterMode = "All";
            BooksView.Refresh(); 
        }

        private void ShowFeatured(object obj)
        {
            _currentFilterMode = "Featured";
            BooksView.Refresh(); 
        }
        private void ResetFilters(object obj)
        {
            foreach (var genre in GenreFilters)
            {
                genre.isSelected = false; 
            }
            BooksView.Refresh();
        }
        private void Logout(object parameter)
        {
            RegistrationWindow regWindow = new RegistrationWindow();
            regWindow.Show();
            if (parameter is Window currentWindow)
            {
                currentWindow.Close();
            }
        }
    }
}