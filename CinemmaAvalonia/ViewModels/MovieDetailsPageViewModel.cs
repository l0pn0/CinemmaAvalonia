using Avalonia;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive;
using System.Text;
using System.Threading.Tasks;

namespace CinemmaAvalonia.ViewModels
{
    public class MovieDetailsPageViewModel : NavigationViewModel
    {
        private string _titletext = string.Empty;
        private string _descriptiontext = string.Empty;
        private string _genre = string.Empty;
        private int _releaseDate;
        private double _rating;
        private double _reviewRating;
        private string _reviewText = string.Empty;

        public string Titletext
        {
            get => _titletext;
            set => this.RaiseAndSetIfChanged(ref _titletext, value);
        }

        public string Descriptiontext
        {
            get => _descriptiontext;
            set => this.RaiseAndSetIfChanged(ref _descriptiontext, value);
        }

        public string Genre
        {
            get => _genre;
            set => this.RaiseAndSetIfChanged(ref _genre, value);
        }


        public int ReleaseDate
        {
            get => _releaseDate;
            set => this.RaiseAndSetIfChanged(ref _releaseDate, value);
        }

        public double Rating
        {
            get => _rating;
            set => this.RaiseAndSetIfChanged(ref _rating, value);
        }

        public double ReviewRating
        {
            get => _reviewRating;
            set => this.RaiseAndSetIfChanged(ref _reviewRating, value);
        }

        public string ReviewText
        {
            get => _reviewText;
            set => this.RaiseAndSetIfChanged(ref _reviewText, value);
        }

        // Команды
        public ReactiveCommand<Unit, Unit> SendReviewCommand { get; }
        public ReactiveCommand<Unit, Unit> BackCommand { get; }

        // ✅ Конструктор с MainViewModel
        public MovieDetailsPageViewModel(MainWindowViewModel? main = null) : base(main)
        {
            SendReviewCommand = ReactiveCommand.Create(SendReview);
            BackCommand = ReactiveCommand.Create(() =>
            {
                // Переход обратно в каталог
                _main?.NavigateToCatalogCommand.Execute().Subscribe();
            });
        }

        // ✅ Метод отправки отзыва
        private void SendReview()
        {
            // Тут можешь добавить логику отправки отзыва
            System.Console.WriteLine($"Отзыв отправлен: {ReviewRating}/5 — {ReviewText}");
        }
        public void LoadBook(CatalogPageViewModel.MoviesItem movie)
        {
            Titletext = movie.Titletext;
            Descriptiontext = movie.Descriptiontext;
            ReleaseDate = movie.ReleaseDate;
            Genre = movie.Genre;
            Rating = movie.Rating;

        }
    }
}
