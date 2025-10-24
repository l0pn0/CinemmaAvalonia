using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CinemmaAvalonia.ViewModels
{
    public class ProfilePageViewModel : NavigationViewModel
    {
        public ObservableCollection<MoviesItem> FavoriteMovie { get; }
        public ObservableCollection<MoviesItem> WatchedMovies { get; }
        public ObservableCollection<MoviesItem> WantToWatchMovies { get; }

        public ProfilePageViewModel()
        {
            FavoriteMovie = new ObservableCollection<MoviesItem>
            {
                 new MoviesItem("Начало", "Кристофер Нолан", 2010, "Фантастика", 4.9),
                 new MoviesItem("Бойцовский клуб", "Дэвид Финчер", 1999, "Драма", 4.8)
            };

            WatchedMovies = new ObservableCollection<MoviesItem>
            {
                new MoviesItem("Побег из Шоушенка", "Фрэнк Дарабонт", 1994, "Драма", 4.9),
                new MoviesItem("Интерстеллар", "Кристофер Нолан", 2014, "Фантастика", 4.8),
                new MoviesItem("Матрица", "Лана и Лилли Вачовски", 1999, "Фантастика", 4.7)
            };

            WantToWatchMovies = new ObservableCollection<MoviesItem>
            {
                 new MoviesItem("Дюна: Часть вторая", "Дени Вильнёв", 2024, "Фантастика", 4.6),
                 new MoviesItem("Джокер 2: Безумие на двоих", "Тодд Филлипс", 2025, "Триллер", 4.5)
            };
        }

        public ProfilePageViewModel(MainWindowViewModel main) : base(main)
        {
            // Можно добавить связанную навигацию при необходимости
        }

        public record MoviesItem(string Titletext, string Descriptiontext, int ReleaseDate, string Genre, double Rating);
    }
}
