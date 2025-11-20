using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace YourOwnLibrary
{
    public class BookManager
    {
        private ObservableCollection<Book> books;
        private Book currentBook;

        public BookManager()
        {
            books = new ObservableCollection<Book>();
        }
        public BookManager(ObservableCollection<Book> books)
        {
            this.books = books;
        }
        public ObservableCollection<Book> Books
        {
            get { return books; }
            set
            {
                books = value;
            }
        }
        public Book CurrentBook
        {
            get { return currentBook; }
            set { currentBook = value; }
        }
        public void AddBook(Book book)
        {
            books.Add(book);
        }
        public void SaveUsersToFileJson(string filePath)
        {
            var json = JsonSerializer.Serialize(books);
            File.WriteAllText(filePath, json);

        }
        public void LoadUsersFromFileJson(string filePath)
        {
            if (File.Exists(filePath))
            {
                var json = File.ReadAllText(filePath);
                books = JsonSerializer.Deserialize<ObservableCollection<Book>>(json);
            }
        }
    }
}
