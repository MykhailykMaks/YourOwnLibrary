using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Converters;

namespace YourOwnLibrary
{
    public class Book
    {
        private string title;
        private string author;
        private int publicationYear;
        private string genre;
        public bool featured {get; set; }   
        public Book(string title, string author, int publicationYear, string genre,bool featured)
        {
            this.title = title;
            this.author = author;
            this.publicationYear = publicationYear;
            this.genre = genre;
            this.featured = featured;
        }
        public Book()
        {
            title = "";
            author = "";
            publicationYear = 0;
            genre = "";
            featured = false;

        }

        public string Title
        {
            get { return title; }
            set { 
                if(!string.IsNullOrWhiteSpace(value))
                    title = value; }
        }

        public string Author
        {
            get { return author; }
            set { 
                if(!string.IsNullOrWhiteSpace(value))
                    author = value; }
        }
        public int PublicationYear
        {
            get { return publicationYear; }
            set
            {
                if (!int.TryParse(value.ToString(), out int parsed))
                {
                    throw new ArgumentException("Project age animal must be an integer");
                }
                publicationYear = parsed;
            }
        }
        public string Genre
        {
            get { return genre; }
            set { 
                if(!string.IsNullOrWhiteSpace(value))
                    genre = value; }
        }

        public override string ToString()
        {
            return $"{Title},{Author},{PublicationYear},{Genre}";
        }


    }
}
