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
        public string filepath = "booktest.json";
        
        private ObservableCollection<Book> _books;
        private Book _currentBook;
        public ObservableCollection<Book> HistoryLogs { get; set; }
        public string historyFilePath = "history.json";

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
        public BookViewModel()
        {
            books = new ObservableCollection<Book>();
            BooksView = CollectionViewSource.GetDefaultView(books);
            AddButtonCommand = new RelayCommand(AddButton);
            ChangeButtonCommand = new RelayCommand(ChangeButton, CanChangeButton);
            CheckButtonCommand = new RelayCommand(CheckButton, CanCheckButton);
            DeleteButtonCommand = new RelayCommand(DeleteButton, CanDeleteButton);
            ShowFeaturedCommand = new RelayCommand(ShowFeatured);
            ShowAllCommand = new RelayCommand(ShowAll);
            HistoryLogs = new ObservableCollection<Book>();
            ShowHistoryWindowCommand = new RelayCommand(OpenHistoryWindow);
            LoadHistory();
        }

      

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
        private void ShowFeatured(object obj)
        {
            BooksView.Filter = item =>
            {
                if (item is Book book)
                {
                    return book.featured;
                }
                return false;
            };
        }
        private void ShowAll(object obj)
        {
            BooksView.Filter = null;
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
    }
}