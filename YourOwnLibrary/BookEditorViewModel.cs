using System;
using System.Collections.Generic;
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
        [JsonIgnore]
        public ICommand SelectImageCommand { get; private set; }
        [JsonIgnore]
        public ICommand SubmitCommand { get; private set; }
        public BookEditorViewModel(Book book = null)
        {
            currentBook = book ?? new Book();

            SelectImageCommand = new RelayCommand(SelectImage);
            SubmitCommand = new RelayCommand(Submit);
        }

        private void SelectImage(object obj)
        {
            var dlg = new Microsoft.Win32.OpenFileDialog();
            dlg.Filter = "Images|*.jpg;*.png;*.jpeg";

            if (dlg.ShowDialog() == true)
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
                    currentBook.picturepath = destPath;
                 
            }
        }

        private void Submit(object obj)
        {
            if (string.IsNullOrWhiteSpace(currentBook.title))
            {
                System.Windows.MessageBox.Show("Введіть назву!");
                return;
            }
            if (string.IsNullOrWhiteSpace(currentBook.author))
            {
                System.Windows.MessageBox.Show("Введіть автора!");
                return;
            }
            if (string.IsNullOrWhiteSpace(currentBook.publisher))
            {
                System.Windows.MessageBox.Show("Введіть видавництво!");
            }
            if (currentBook.publicationYear <= 0 || currentBook.publicationYear > DateTime.Now.Year)
            {
                System.Windows.MessageBox.Show("Введіть коректний рік видання!");
                return;
            }
            if (currentBook.isNovel == true) this.currentBook.genre = "Новела";
            else if (currentBook.isRoman == true) this.currentBook.genre = "Роман";
            else if (currentBook.isDetective == true) this.currentBook.genre = "Детектив";
            else if (currentBook.isPovist == true) this.currentBook.genre = "Повість";
            else if (currentBook.isFantasy == true) this.currentBook.genre = "Фентезі";
            if (currentBook.pagecount <= 0)
            {
                System.Windows.MessageBox.Show("Введіть коректну кількість сторінок!");
                return;
            }
            if (string.IsNullOrEmpty(currentBook.genre))
            {
                System.Windows.MessageBox.Show("Будь ласка, оберіть жанр!");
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


    }
}
