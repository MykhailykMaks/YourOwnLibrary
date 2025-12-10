using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using System.Windows.Data;
using System.Windows.Input;

namespace YourOwnLibrary
{
    public class BookViewModel : INotifyPropertyChanged
    {
        public string filepath;
        public string historyFilePath;

        private readonly JsonFileService<ObservableCollection<Book>> _fileService;
        private readonly IDialogService _dialogService;

        public BookFilterViewModel FilterVM { get; set; }

        private ObservableCollection<Book> _books;
        private Book _currentBook;
        public ObservableCollection<Book> HistoryLogs { get; set; }

        private bool _isMenuVisible = true;

        [JsonIgnore] public ICommand AddButtonCommand { get; private set; }
        [JsonIgnore] public ICommand CheckButtonCommand { get; private set; }
        [JsonIgnore] public ICommand DeleteButtonCommand { get; private set; }
        [JsonIgnore] public ICommand ChangeButtonCommand { get; private set; }
        [JsonIgnore] public ICommand ShowHistoryWindowCommand { get; private set; }
        [JsonIgnore] public ICommand ToggleMenuCommand { get; private set; }
        [JsonIgnore] public ICommand LogoutCommand { get; private set; }

        [JsonIgnore] public ICommand ShowFeaturedCommand { get; private set; }
        [JsonIgnore] public ICommand ShowAllCommand { get; private set; }
        [JsonIgnore] public ICommand FilterCommand { get; private set; }
        [JsonIgnore] public ICommand ResetFiltersCommand { get; private set; }

        public ICollectionView BooksView { get; private set; }

        public string searchText
        {
            get { return FilterVM.SearchText; }
            set
            {
                if (FilterVM.SearchText != value)
                {
                    FilterVM.SearchText = value;
                    OnPropertyChanged();
                }
            }
        }

        public ObservableCollection<GenreItem> GenreFilters
        {
            get { return FilterVM.GenreFilters; }
            set { }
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

            _fileService = new JsonFileService<ObservableCollection<Book>>();
            _dialogService = new WpfDialogService();
            FilterVM = new BookFilterViewModel();

            books = _fileService.Load(filepath);
            HistoryLogs = _fileService.Load(historyFilePath);

            BooksView = CollectionViewSource.GetDefaultView(books);
            BooksView.Filter = FilterVM.Filter;
            FilterVM.OnFilterChanged += () => BooksView.Refresh();

            AddButtonCommand = new RelayCommand(AddButton);
            ChangeButtonCommand = new RelayCommand(ChangeButton, CanChangeButton);
            CheckButtonCommand = new RelayCommand(CheckButton, CanCheckButton);
            DeleteButtonCommand = new RelayCommand(DeleteButton, CanDeleteButton);
            ShowHistoryWindowCommand = new RelayCommand(OpenHistoryWindow);
            ToggleMenuCommand = new RelayCommand(obj => isMenuVisible = !isMenuVisible);
            LogoutCommand = new RelayCommand(Logout);

            ShowFeaturedCommand = FilterVM.ShowFeaturedCommand;
            ShowAllCommand = FilterVM.ShowAllCommand;
            ResetFiltersCommand = FilterVM.ResetFiltersCommand;
            FilterCommand = FilterVM.RefreshCommand;
        }

        public event PropertyChangedEventHandler PropertyChanged;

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

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        public void AddBook()
        {
            books.Add(currentBook);
        }

        private void AddButton(object obj)
        {
            Book newBook = new Book();
            var bookadd = new BookEditorViewModel(books);

            if (_dialogService.ShowAddBookDialog(bookadd))
            {
                currentBook = bookadd.currentBook;
                AddBook();
                _fileService.Save(filepath, books);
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
                _dialogService.ShowBookInfo(checkedBook);
                _fileService.Save(filepath, books);
                AddToHistory(checkedBook);
            }
        }

        private bool CanDeleteButton(object parameter)
        {
            if (currentBook == null) return false;
            return true;
        }

        private void DeleteButton(object parameter)
        {
            var selectedItems = parameter as System.Collections.IList;

            if (selectedItems == null || selectedItems.Count == 0)
            {
                _dialogService.ShowMessage("Будь ласка, виберіть хоча б одну заявку для видалення.");
                return;
            }

            if (_dialogService.Confirm($"Ви точно хочете видалити {selectedItems.Count} заявок?", "Підтвердження видалення"))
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
            if (parameter is System.Collections.IList selectedItems)
            {
                return selectedItems.Count == 1;
            }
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

            _fileService.Save(historyFilePath, HistoryLogs);
        }

        private void OpenHistoryWindow(object obj)
        {
            _dialogService.ShowHistory(this);
        }

        private void Logout(object parameter)
        {
            _dialogService.Logout();
        }
    }
}