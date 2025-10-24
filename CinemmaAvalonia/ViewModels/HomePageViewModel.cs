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
    public class HomePageViewModel : ReactiveObject
    {
        // Модели элементов — простые классы внутри VM
        public class FeatureItem
        {
            public string Icon { get; set; } = "";
            public string Title { get; set; } = "";
            public string Description { get; set; } = "";
        }

        public class MoviesItem 
        {
            public string Titletext { get; set; } = "";
            public string Descriptiontext { get; set; } = "";
            public string ReleaseDate { get; set; } = "";
            public string Rating { get; set; } = "";
            public string PosterUrltext { get; set; } = "";
            public string Genre { get; set; } = "";
        }

        public ObservableCollection<FeatureItem> FeatureItems { get; } = new();
        public ObservableCollection<MoviesItem> MovieItems { get; } = new();

        public ReactiveCommand<Unit, Unit> GoToCatalogCommand { get; }

        // Конструктор принимает MainViewModel (nullable) — чтобы вызывать навигацию
        public HomePageViewModel(MainWindowViewModel? main = null)
        {
            // Пример наполнения (можешь заменить своими данными)
            FeatureItems.Add(new FeatureItem { Icon = "🔎", Title = "Поиск", Description = "Быстрый поиск по названию и автору" });
            FeatureItems.Add(new FeatureItem { Icon = "⭐", Title = "Рейтинги", Description = "Лучшие книги по рейтингам" });
            FeatureItems.Add(new FeatureItem { Icon = "📦", Title = "Доставка", Description = "Быстрая доставка до дома" });

            MovieItems.Add(new MoviesItem{ Titletext = "Гарри Поттер и философский камень", Descriptiontext = "Фэнтези, приключения", ReleaseDate = "2001", Rating = "4.8", PosterUrltext = "avares://CinemmaAvalonia/MovieImages/harrypotter.png", Genre = "Фэнтези, приключения" });
            MovieItems.Add(new MoviesItem{Titletext = "Преступление и наказание",Descriptiontext = "Драма, экранизация",ReleaseDate = "1969",Rating = "4.7",PosterUrltext = "avares://CinemmaAvalonia/MovieImages/harrypotter.png", Genre = "Драма" });
            MovieItems.Add(new MoviesItem{Titletext = "1984",Descriptiontext = "Антиутопия, триллер",ReleaseDate = "1984",Rating = "4.5",PosterUrltext = "avares://CinemmaAvalonia/MovieImages/harrypotter.png", Genre  = "Антиутопия" });

            if (main != null)
            {
                // Команда вызывает команду навигации в NavigationViewModel
                GoToCatalogCommand = ReactiveCommand.CreateFromObservable(() =>
                    main.Navigation.NavigateToCatalogCommand.Execute().Catch(Observable.Empty<Unit>())
                );
            }
            else
            {
                // безопасная заглушка (например, дизайнер)
                GoToCatalogCommand = ReactiveCommand.Create(() => { });
            }
        }
    }
}
