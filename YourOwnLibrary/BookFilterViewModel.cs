using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace YourOwnLibrary
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel;
    using System.Linq;
    using System.Runtime.CompilerServices;
    using System.Windows.Input;
        public class BookFilterViewModel : INotifyPropertyChanged
        {
            public event Action OnFilterChanged;

            private string _searchText;
            private string _currentFilterMode = "All";
            public string SearchText
            {
                get => _searchText;
                set
                {
                    if (_searchText != value)
                    {
                        _searchText = value;
                        OnPropertyChanged();
                        OnFilterChanged?.Invoke();
                    }
                }
            }

            public string CurrentFilterMode
            {
                get => _currentFilterMode;
                set
                {
                    _currentFilterMode = value;
                    OnPropertyChanged();
                    OnFilterChanged?.Invoke();
                }
            }

            public ObservableCollection<GenreItem> GenreFilters { get; set; }
            public ICommand ShowFeaturedCommand { get; private set; }
            public ICommand ShowAllCommand { get; private set; }
            public ICommand ResetFiltersCommand { get; private set; }
            public ICommand RefreshCommand { get; private set; } 

            public BookFilterViewModel()
            {
                GenreFilters = new ObservableCollection<GenreItem>
            {
                new GenreItem("Фентезі"), new GenreItem("Фантастика"),
                new GenreItem("Романтика"), new GenreItem("Історичні"),
                new GenreItem("Хоррор"), new GenreItem("Пригоди"),
                new GenreItem("Наукові"), new GenreItem("Для дітей"),
                new GenreItem("Драма"), new GenreItem("Детектив")
            };
                ShowFeaturedCommand = new RelayCommand(obj => CurrentFilterMode = "Featured");
                ShowAllCommand = new RelayCommand(obj => CurrentFilterMode = "All");

                // Скидання фільтрів
                ResetFiltersCommand = new RelayCommand(obj =>
                {
                    SearchText = "";
                    CurrentFilterMode = "All";
                    foreach (var g in GenreFilters) g.isSelected = false;
                    OnFilterChanged?.Invoke();
                });

                RefreshCommand = new RelayCommand(obj => OnFilterChanged?.Invoke());
            }
            public bool Filter(object obj)
            {
                if (obj is not Book book) return false;
                bool matchesSearch = true;
                if (!string.IsNullOrWhiteSpace(SearchText) && SearchText != "Пошук...")
                {
                    matchesSearch = book.title.Contains(SearchText, StringComparison.OrdinalIgnoreCase);
                }
                bool matchesMode = true;
                if (CurrentFilterMode == "Featured")
                {
                    matchesMode = book.featured;
                }
                bool matchesGenre = true;
                var selectedFilterGenres = GenreFilters
                                            .Where(g => g.isSelected)
                                            .Select(g => g.Name)
                                            .ToList();

                if (selectedFilterGenres.Count > 0)
                {
                    if (book.genres != null)
                    {
                        matchesGenre = book.genres.Any(bg => selectedFilterGenres.Contains(bg));
                    }
                    else
                    {
                        matchesGenre = false;
                    }
                }

                return matchesSearch && matchesMode && matchesGenre;
            }

            public event PropertyChangedEventHandler PropertyChanged;
            protected void OnPropertyChanged([CallerMemberName] string name = null)
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
            }
        }
    }

