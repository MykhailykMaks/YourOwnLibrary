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
namespace YourOwnLibrary
{
    public class Book : INotifyPropertyChanged
    {
        private string _title;
        private string _author;
        private string _publisher;
        private int _publicationYear;
        private string _genre;
        private int _pagecount;
        private bool _featured;
        private string _picturepath;
        public bool isFantasy { get; set; }
        public bool isRoman { get; set; }
        public bool isPovist { get; set; }
        public bool isNovel { get; set; }
        public bool isDetective { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        [JsonIgnore]
        public ICommand AddPicture { get; set; }
        [JsonIgnore]
        public ICommand SubmitCommand { get; private set; }
        public Book(string _title, string _author, string _publisher  ,int _publicationYear, string _genre,int _pagecount ,string _picturepath)
        {
            this._title = _title;
            this._author = _author;
            this._publisher = _publisher;
            this._publicationYear = _publicationYear;
            this._genre = _genre;
            this._pagecount = _pagecount;
            this._picturepath = _picturepath;
        }
        public Book()
        {
            _title = "";
            _author = "";
            _publisher = "";
            _publicationYear = 0;
            _genre = "";
            _pagecount = 0;
            _picturepath = "";
            _featured = false;
            SubmitCommand = new RelayCommand(SaveBook);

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
        public string genre
        {
            get { return _genre; }
            set { _genre = value;OnPropertyChanged(nameof(genre)); }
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

        private void SaveBook(object obj)
        {
            
        }


    }
}
