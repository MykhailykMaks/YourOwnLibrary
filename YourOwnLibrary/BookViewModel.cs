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
using System.Windows.Input;

namespace YourOwnLibrary
{
    public class BookViewModel : INotifyPropertyChanged
    {
        public string filepath = "booktest.json";
        
        private ObservableCollection<Book> _books;
        private Book _currentBook;
        [JsonIgnore]
        public ICommand AddButtonCommand { get; private set; }
        public BookViewModel()
        {
            books = new ObservableCollection<Book>();
            AddButtonCommand = new RelayCommand(AddButton);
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
                books = JsonSerializer.Deserialize<ObservableCollection<Book>>(json) ?? new ObservableCollection<Book>();
            }
        }

        public void AddBook()
        {
            books.Add(currentBook);
            currentBook = new Book();
        }

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }

        private void AddButton(object obj)
        {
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
    }
}