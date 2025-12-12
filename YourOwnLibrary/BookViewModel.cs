using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using System.Windows.Data;
using System.Windows.Input;

namespace YourOwnLibrary
{
    public class BookViewModel : INotifyPropertyChanged
    {
        public string filepath;

        private readonly JsonFileService<ObservableCollection<Book>> _fileService;
        private readonly IDialogService _dialogService;
        private readonly UserService _userService; 
        private readonly HistoryViewModel _historyVM;
        public BookSortViewModel SortVM { get; set; }
        public BookFilterViewModel FilterVM { get; set; }

        private ObservableCollection<Book> _books;
        private Book _currentBook;
        private bool _isMenuVisible = true;
        public string CurrentUserNameDisplay
        {
            get
            {
                if (_userService.IsLoggedIn && _userService.CurrentUser != null)
                {
                    return _userService.CurrentUser.Username; 
                }
                return "ГІСТЬ";
            }
        }
        [JsonIgnore] public ICommand AddButtonCommand { get; private set; }
        [JsonIgnore] public ICommand CheckButtonCommand { get; private set; }
        [JsonIgnore] public ICommand DeleteButtonCommand { get; private set; }
        [JsonIgnore] public ICommand ChangeButtonCommand { get; private set; }
        [JsonIgnore] public ICommand ShowHistoryWindowCommand { get; private set; }
        [JsonIgnore] public ICommand ToggleMenuCommand { get; private set; }
        [JsonIgnore] public ICommand OpenAccountCommand { get; private set; }
        [JsonIgnore] public ICommand ShowFeaturedCommand { get; private set; }
        [JsonIgnore] public ICommand ShowAllCommand { get; private set; }
        [JsonIgnore] public ICommand FilterCommand { get; private set; }
        [JsonIgnore] public ICommand ResetFiltersCommand { get; private set; }

        public ICollectionView BooksView { get; private set; }

        public bool isMenuVisible
        {
            get => _isMenuVisible;
            set { _isMenuVisible = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Book> books
        {
            get { return _books; }
            set { _books = value; OnPropertyChanged(); }
        }

        public Book currentBook
        {
            get { return _currentBook; }
            set { _currentBook = value; OnPropertyChanged(); }
        }
        public BookViewModel(string userBookPath, string userHistoryPath, UserService userService)
        {
            this.filepath = userBookPath;
            _userService = userService;
            _fileService = new JsonFileService<ObservableCollection<Book>>();
            _dialogService = new WpfDialogService();
            FilterVM = new BookFilterViewModel();
            SortVM = new BookSortViewModel();
            _historyVM = new HistoryViewModel(userHistoryPath);
            _userService.PropertyChanged += (sender, e) =>
            {
                if (e.PropertyName == nameof(UserService.IsLoggedIn) ||
                    e.PropertyName == nameof(UserService.CurrentUser))
                {
                    ReloadBooks();
                }
            };
            _userService.PropertyChanged += _userService_PropertyChanged;
            books = _fileService.Load(filepath) ?? new ObservableCollection<Book>();
            BooksView = CollectionViewSource.GetDefaultView(books);
            BooksView.Filter = new Predicate<object>(FilterVM.Filter);
            FilterVM.OnFilterChanged += () => BooksView.Refresh();
            SortVM.OnSortChanged += ApplySort;
            AddButtonCommand = new RelayCommand(AddButton);
            ChangeButtonCommand = new RelayCommand(ChangeButton, CanChangeButton);
            CheckButtonCommand = new RelayCommand(CheckButton, CanCheckButton);
            DeleteButtonCommand = new RelayCommand(DeleteButton, CanDeleteButton);

            ShowHistoryWindowCommand = new RelayCommand(obj => _dialogService.ShowHistory(_historyVM));

            ToggleMenuCommand = new RelayCommand(obj => isMenuVisible = !isMenuVisible);
            OpenAccountCommand = new RelayCommand(OpenAccount);

            ShowFeaturedCommand = FilterVM.ShowFeaturedCommand;
            ShowAllCommand = FilterVM.ShowAllCommand;
            ResetFiltersCommand = new RelayCommand(obj =>
            {
                FilterVM.ResetFiltersCommand.Execute(null); 
                SortVM.Reset(); 
            });
            FilterCommand = FilterVM.RefreshCommand;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private void AddButton(object obj)
        {
            Book newBook = new Book();
            var bookEditor = new BookEditorViewModel(books);

            if (_dialogService.ShowAddBookDialog(bookEditor))
            {
                currentBook = bookEditor.currentBook;
                books.Add(currentBook);
                _fileService.Save(filepath, books);
            }
        }

        private bool CanCheckButton(object parameter) => parameter is Book || currentBook != null;

        private void CheckButton(object parameter)
        {
            var checkedBook = currentBook;
            if (checkedBook != null)
            {
                _dialogService.ShowBookInfo(checkedBook);
                _fileService.Save(filepath, books);
                _historyVM.AddToHistory(checkedBook);
            }
        }

        private bool CanDeleteButton(object parameter) => currentBook != null;

        private void DeleteButton(object parameter)
        {
            var selectedItems = parameter as System.Collections.IList;

            if (selectedItems == null || selectedItems.Count == 0)
            {
                _dialogService.ShowMessage("Будь ласка, виберіть хоча б одну книгу для видалення.");
                return;
            }

            if (_dialogService.Confirm($"Ви точно хочете видалити {selectedItems.Count} книг?", "Підтвердження видалення"))
            {
                var itemsToDelete = selectedItems.Cast<Book>().ToList();
                foreach (var book in itemsToDelete)
                {
                    books.Remove(book);
                }
                _fileService.Save(filepath, books);
            }
        }

        private bool CanChangeButton(object parameter)
        {
            if (parameter is System.Collections.IList selectedItems) return selectedItems.Count == 1;
            if (parameter is Book) return true;
            return false;
        }

        private void ChangeButton(object parameter)
        {
            var booktochange = new BookEditorViewModel(books, currentBook);
            if (booktochange != null)
            {
                if (_dialogService.ShowChangeBookDialog(booktochange))
                {
                    _fileService.Save(filepath, books);
                    BooksView.Refresh();
                }
            }
        }
        private void DeleteGuestFiles()
        {
            try
            {
                if (System.IO.File.Exists("default_books.json"))
                    System.IO.File.Delete("default_books.json");

                if (System.IO.File.Exists("default_history.json"))
                    System.IO.File.Delete("default_history.json");
            }
            catch (Exception ex)
            {
            }
        }
        private void OpenAccount(object obj)
        {
            var accountVM = new UserAccountViewModel(_userService, _dialogService);
            _dialogService.ShowAccountWindow(accountVM);
        }
        private void ApplySort()
        {
            BooksView.SortDescriptions.Clear();
            var direction = SortVM.IsDescending ? ListSortDirection.Descending : ListSortDirection.Ascending;
            string sortProperty = "";

            switch (SortVM.SelectedSortField)
            {
                case "Назва": sortProperty = "title"; break;
                case "Автор": sortProperty = "author"; break;
                case "Рік видання": sortProperty = "publicationYear"; break;
                case "Кількість сторінок": sortProperty = "pagecount"; break;
                default: sortProperty = "title"; break;
            }

            if (!string.IsNullOrEmpty(sortProperty))
            {
                BooksView.SortDescriptions.Add(new SortDescription(sortProperty, direction));
            }
        }
        public void ReloadBooks()
        {
            string newBookPath = "default_books.json";
            string newHistoryPath = "default_history.json";
            if (_userService.IsLoggedIn)
            {
                DeleteGuestFiles();
            }
            else
            {
                DeleteGuestFiles();
            }
            if (_userService.IsLoggedIn && _userService.CurrentUser != null)
            {
                if (!string.IsNullOrEmpty(_userService.CurrentUser.pathtobooks))
                {
                    newBookPath = _userService.CurrentUser.pathtobooks;
                }

                if (!string.IsNullOrEmpty(_userService.CurrentUser.pathtobookhistory))
                {
                    newHistoryPath = _userService.CurrentUser.pathtobookhistory;
                }
            }
            this.filepath = newBookPath;
            var loadedBooks = _fileService.Load(this.filepath);
            books = loadedBooks ?? new ObservableCollection<Book>();
            BooksView = CollectionViewSource.GetDefaultView(books);
            BooksView.Filter = FilterVM.Filter;
            FilterVM.OnFilterChanged += () => BooksView.Refresh();
            ApplySort();
            OnPropertyChanged(nameof(books));
            OnPropertyChanged(nameof(BooksView));
            BooksView.Refresh();
            _historyVM.ReloadHistory(newHistoryPath);
        }
        private void _userService_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(UserService.IsLoggedIn) ||
                e.PropertyName == nameof(UserService.CurrentUser))
            {
                ReloadBooks(); 
                OnPropertyChanged(nameof(CurrentUserNameDisplay));
            }
        }
    }
}