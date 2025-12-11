using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace YourOwnLibrary
{
    public class HistoryViewModel : INotifyPropertyChanged
    {
        private string _path;
        private readonly JsonFileService<ObservableCollection<Book>> _fileService;
        public ICommand CloseWindowCommand { get; private set; }
        private ObservableCollection<Book> _logs;
        public ObservableCollection<Book> Logs
        {
            get => _logs;
            set { _logs = value; OnPropertyChanged(); }
        }

        public HistoryViewModel(string path)
        {
            _path = path;
            _fileService = new JsonFileService<ObservableCollection<Book>>();
            CloseWindowCommand = new RelayCommand(CloseWindow);
            Logs = _fileService.Load(_path) ?? new ObservableCollection<Book>();
        }

        public void AddToHistory(Book book)
        {
            var existing = Logs.FirstOrDefault(b => b.title == book.title && b.author == book.author);
            if (existing != null) Logs.Remove(existing);
            Logs.Insert(0, book);
            if (Logs.Count > 20) Logs.RemoveAt(Logs.Count - 1);

            _fileService.Save(_path, Logs);
        }
        public void ReloadHistory(string newPath)
        {
            _path = newPath;
            var newLogs = _fileService.Load(_path);
            Logs = newLogs ?? new ObservableCollection<Book>();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
        private void CloseWindow(object parameter)
        {
            if (parameter is Window window)
            {
                window.Close();
            }
        }
    }
}
