using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Reactive;
using System.Reactive.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemmaAvalonia.ViewModels
{
    public class CatalogPageViewModel : NavigationViewModel
    {
        private string _searchQuery = string.Empty;
        private string _selectedGenre = "Все жанры";
        private ReadOnlyObservableCollection<MoviesItem> _filteredMovies;

        public ObservableCollection<MoviesItem> Movies { get; private set; }
        public ReadOnlyObservableCollection<MoviesItem> FilteredMovies => _filteredMovies;

        public ObservableCollection<string> Genres { get; } = new ObservableCollection<string>();

        public string SearchQuery
        {
            get => _searchQuery;
            set => this.RaiseAndSetIfChanged(ref _searchQuery, value);
        }

        public string SelectedGenre
        {
            get => _selectedGenre;
            set => this.RaiseAndSetIfChanged(ref _selectedGenre, value);
        }

        public ReactiveCommand<Unit, Unit> SearchCommand { get; private set; }
        public ReactiveCommand<MoviesItem, Unit> OpenDetailsCommand { get; private set; }

        // 🔹 Конструктор по умолчанию
        public CatalogPageViewModel()
        {
            Initialize();
        }

        // 🔹 Конструктор с навигацией
        public CatalogPageViewModel(MainWindowViewModel main) : base(main)
        {
            Initialize();
        }

        private void Initialize()
        {
            // Загружаем фильмы
            Movies = LoadMovies();

            // Заполняем список жанров
            var uniqueGenres = Movies
                .SelectMany(m => m.Genre.Split(',', StringSplitOptions.TrimEntries))
                .Distinct()
                .OrderBy(g => g);

            Genres.Clear();
            Genres.Add("Все жанры");
            foreach (var genre in uniqueGenres)
                Genres.Add(genre);

            // Реактивная фильтрация по названию и жанру
            var derived = this
                .WhenAnyValue(vm => vm.SearchQuery, vm => vm.SelectedGenre)
                .Throttle(TimeSpan.FromMilliseconds(150))
                .Select(_ => Movies.Where(FilterByQuery))
                .ObserveOn(RxApp.MainThreadScheduler); // чтобы изменения коллекции были в UI-потоке

            var backing = new ObservableCollection<MoviesItem>();
            _filteredMovies = new ReadOnlyObservableCollection<MoviesItem>(backing);

            derived.Subscribe(items =>
            {
                backing.Clear();
                foreach (var item in items)
                    backing.Add(item);
            });
            // Команды
            SearchCommand = ReactiveCommand.Create(() => { });

            OpenDetailsCommand = ReactiveCommand.Create<MoviesItem>(movie =>
            {
                if (movie == null) return;

                var detailsVm = new MovieDetailsPageViewModel(_main)
                {
                    Titletext = movie.Titletext,
                    Descriptiontext = movie.Descriptiontext,
                    ReleaseDate = movie.ReleaseDate,
                    Genre = movie.Genre,
                    Rating = movie.Rating,
                };

                _main!.CurrentView = detailsVm;
            });
        }

        // Фильтр по названию и жанру
        private bool FilterByQuery(MoviesItem movie)
        {
            var q = SearchQuery?.Trim() ?? string.Empty;
            if (!string.IsNullOrWhiteSpace(q) &&
                (movie.Titletext?.IndexOf(q, StringComparison.OrdinalIgnoreCase) ?? -1) < 0)
                return false;

            if (SelectedGenre != "Все жанры" &&
                !movie.Genre.Split(',', StringSplitOptions.TrimEntries).Contains(SelectedGenre))
                return false;

            return true;
        }

        // Пример фильмов
        private ObservableCollection<MoviesItem> LoadMovies() => new ObservableCollection<MoviesItem>
        {
            new MoviesItem("Гарри Поттер и философский камень", "Мальчик-волшебник начинает своё приключение в Хогвартсе", 2001, "Фэнтези, приключения", 4.8),
            new MoviesItem("Властелин колец: Братство кольца", "Начало эпического путешествия к уничтожению Кольца Всевластья", 2001, "Фэнтези, приключения", 4.9),
            new MoviesItem("Интерстеллар", "Группа исследователей ищет новый дом для человечества", 2014, "Научная фантастика", 4.7),
            new MoviesItem("Темный рыцарь", "Бэтмен сталкивается с хаосом, порождённым Джокером", 2008, "Боевик, триллер", 4.9),
            new MoviesItem("Начало", "Погружение в мир снов и подсознания", 2010, "Научная фантастика, триллер", 4.8)
        };

        // Модель фильма
        public record MoviesItem(string Titletext, string Descriptiontext, int ReleaseDate, string Genre, double Rating);
    }
}
