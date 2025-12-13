using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Xml.Linq;
using System.IO;
namespace YourOwnLibrary
{
    public class Book : INotifyPropertyChanged
    {
        private string _title;
        private string _author;
        private string _publisher;
        private int _publicationYear;
        public HashSet<string> _genres;
        private int _pagecount;
        private bool _featured;
        private string _picturepath;
        private bool _isAvailable;
        private int? _rating;
        [JsonIgnore]
        public string FullImagePath
        {
            get
            {
                if (string.IsNullOrEmpty(_picturepath)) return null;
                if (Path.IsPathRooted(_picturepath)) return _picturepath;
                return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _picturepath);
            }
        }


        public event PropertyChangedEventHandler? PropertyChanged;

        
        public Book(string _title, string _author, string _publisher  ,int _publicationYear, HashSet<string> _genres, int _pagecount ,string _picturepath)
        {
            this._title = _title;
            this._author = _author;
            this._publisher = _publisher;
            this._publicationYear = _publicationYear;
            this._genres = _genres;
            this._pagecount = _pagecount;
            this._picturepath = _picturepath;
        }
        public Book()
        {
            _title = "";
            _author = "";
            _publisher = "";
            _publicationYear = 0;
            _genres = new HashSet<string>();
            _pagecount = 0;
            _picturepath = "";
            _featured = false;
            _isAvailable = true; 
            _rating = null;


        }

        

        public string title
        {
            get { return _title; }
            set { 
                
                    _title = value;
                OnPropertyChanged(nameof(title));
            }
        }
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


        public string author
        {
            get { return _author; }
            set { _author = value;OnPropertyChanged(nameof(author));}
        }
        public string publisher
        {
            get { return _publisher; }
            set { _publisher = value;OnPropertyChanged(nameof(publisher)); }
        }
        public int publicationYear
        {
            get { return _publicationYear; }
            set { _publicationYear = value;OnPropertyChanged(nameof(publicationYear)); }
        }
        public HashSet<string> genres
        {
            get { return _genres; }
            set { _genres = value;OnPropertyChanged(nameof(genres)); }
        }
        public int pagecount
        {
            get { return _pagecount; }
            set { _pagecount = value;OnPropertyChanged(nameof(pagecount)); }
        }
        public string picturepath
        {
            get { return _picturepath; }
            set { _picturepath = value;OnPropertyChanged(nameof(picturepath)); }
        }
     
        public bool featured
        {
            get { return _featured; }
            set { _featured = value;OnPropertyChanged(nameof(featured)); }
        }
        public bool isAvailable
        {
            get { return _isAvailable; }
            set { _isAvailable = value; OnPropertyChanged(nameof(isAvailable)); }
        }
        public int? rating
        {
            get { return _rating; }
            set
            {
                if (value < 0) value = 0;
                if (value > 10) value = 10;

                _rating = value;
                OnPropertyChanged(nameof(rating));
            }
        }




    }
}
