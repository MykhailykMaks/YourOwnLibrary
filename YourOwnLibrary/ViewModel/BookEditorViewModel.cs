using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace YourOwnLibrary
{
    public class BookEditorViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public Book currentBook { get; set; }
        private IEnumerable<Book> _existingBooks;
        public ObservableCollection<GenreItem> AvailableGenres { get; set; }
        [JsonIgnore]
        public ICommand SelectImageCommand { get; private set; }
        [JsonIgnore]
        public ICommand SubmitCommand { get; private set; }
       
        public BookEditorViewModel(IEnumerable<Book> existingBooks, Book book = null)
        {
            currentBook = book ?? new Book();
            var allGenres = new List<string>
            {
                
                "Фентезі", "Фантастика", "Детектив", "Романтика",
            "Історичні", "Хоррор", "Пригоди", "Наукові",
            "Для дітей", "Драма"
        };
            AvailableGenres = new ObservableCollection<GenreItem>();
            foreach (var genreName in allGenres)
            {
                var item = new GenreItem(genreName);
                if (currentBook.genres != null && currentBook.genres.Contains(genreName))
                {
                    item.isSelected = true;
                }

                AvailableGenres.Add(item);
            }
            _existingBooks = existingBooks;
            SelectImageCommand = new RelayCommand(SelectImage);
            SubmitCommand = new RelayCommand(Submit);
            
        }
        public void SaveGenres()
        {
            currentBook.genres.Clear();

            foreach (var item in AvailableGenres)
            {
                if (item.isSelected)
                {
                    currentBook.genres.Add(item.Name);
                }
            }
        }
        private void SelectImage(object obj)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.Filter = "Images|*.jpg;*.png;*.jpeg";

            if (dlg.ShowDialog() == true)
            {
                try
                {
                    string sourceFile = dlg.FileName;
                    string appDir = AppDomain.CurrentDomain.BaseDirectory;
                    string coversDir = System.IO.Path.Combine(appDir, "Covers");
                    if (!System.IO.Directory.Exists(coversDir))
                        System.IO.Directory.CreateDirectory(coversDir);
                    string ext = System.IO.Path.GetExtension(sourceFile);
                    string newName = Guid.NewGuid().ToString() + ext;
                    string destPath = System.IO.Path.Combine(coversDir, newName);
                    System.IO.File.Copy(sourceFile, destPath, true);
                    string relativePath = System.IO.Path.Combine("Covers", newName);

                    currentBook.picturepath = relativePath;
                    OnPropertyChanged(nameof(currentBook));
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Помилка при завантаженні фото: {ex.Message}");
                }
            }
        }

        private void Submit(object obj)
        {
            SaveGenres();
            if (string.IsNullOrWhiteSpace(currentBook.title))
            {
                System.Windows.MessageBox.Show("Введіть назву!");
                return;
            }
            bool isDuplicate = false;
            string titleToCheck = currentBook.title.Trim();
            if (_existingBooks != null)
            {
                foreach (var b in _existingBooks)
                {
                    if (b != currentBook)
                    {
                        if (b.title != null && b.title.Equals(titleToCheck, StringComparison.OrdinalIgnoreCase))
                        {
                            isDuplicate = true;
                            break; 
                        }
                    }
                }

                if (isDuplicate)
                {
                    System.Windows.MessageBox.Show("Книга з такою назвою вже існує! Придумайте іншу.", "Дублікат");
                    return;
                }
            }
            if (string.IsNullOrWhiteSpace(currentBook.author))
            {
                System.Windows.MessageBox.Show("Введіть автора!");
                return;
            }
            if (string.IsNullOrWhiteSpace(currentBook.publisher))
            {
                System.Windows.MessageBox.Show("Введіть видавництво!");
                return;
            }
            if (currentBook.publicationYear <= 0 || currentBook.publicationYear > DateTime.Now.Year)
            {
                System.Windows.MessageBox.Show("Введіть коректний рік видання!");
                return;
            }
            if (currentBook.pagecount <= 0)
            {
                System.Windows.MessageBox.Show("Введіть коректну кількість сторінок!");
                return;
            }
            if (currentBook.genres == null || currentBook.genres.Count == 0)
            {
                System.Windows.MessageBox.Show("Будь ласка, оберіть жанр!");
                return;
            }
            if(currentBook.rating < 0 || currentBook.rating > 10 || currentBook.rating == null)
            {
                System.Windows.MessageBox.Show("Рейтинг повинен бути від 0 до 10!");
                return;
            }
            if (string.IsNullOrWhiteSpace(currentBook.picturepath))
            {
                System.Windows.MessageBox.Show("Будь ласка, додайте зображення обкладинки!");
                return;
            }

            if (obj is System.Windows.Window w)
            {
                w.DialogResult = true;
                w.Close();
            }
        }

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
