using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace YourOwnLibrary
{
    public class BookManager
    {
         private List<Book> books;
        private Book currentBook;

        public BookManager()
        {
            books = new List<Book>();
        }
        public BookManager(List<Book> books)
        {
            this.books = books;
        }
        public List<Book> Books()
        {
            return books;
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
                books = JsonSerializer.Deserialize<List<Book>>(json);
            }
        }
    }
}
