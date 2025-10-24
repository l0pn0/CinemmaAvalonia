using ReactiveUI;
using System;
using System.Reactive;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Reactive.Subjects;

namespace CinemmaAvalonia.ViewModels
{
    public class NavigationViewModel : ReactiveObject
    {
        protected readonly MainWindowViewModel? _main;
        private readonly Subject<string> _navigationRequested = new();

        public IObservable<string> NavigationRequested => _navigationRequested;

        // 🔹 Команды навигации
        public ReactiveCommand<Unit, Unit> NavigateToHomeCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToCatalogCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToProfileCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToLoginCommand { get; }
        public ReactiveCommand<Unit, Unit> NavigateToRegistrationCommand { get; }

        // 🔹 Пустой конструктор (для XAML)
        public NavigationViewModel()
        {
            NavigateToHomeCommand = ReactiveCommand.Create(() => _navigationRequested.OnNext("Home"));
            NavigateToCatalogCommand = ReactiveCommand.Create(() => _navigationRequested.OnNext("Catalog"));
            NavigateToProfileCommand = ReactiveCommand.Create(() => _navigationRequested.OnNext("Profile"));
            NavigateToLoginCommand = ReactiveCommand.Create(() => _navigationRequested.OnNext("Login"));
            NavigateToRegistrationCommand = ReactiveCommand.Create(() => _navigationRequested.OnNext("Registration"));
        }

        // 🔹 Основной конструктор для связи с MainWindowViewModel
        public NavigationViewModel(MainWindowViewModel main) : this()
        {
            _main = main;

            // ⚙️ Исправлено: теперь навигация происходит в UI-потоке Avalonia
            NavigationRequested
                .ObserveOn(RxApp.MainThreadScheduler)
                .Subscribe(target =>
                {
                    switch (target)
                    {
                        case "Home":
                            _main.CurrentView = new HomePageViewModel(_main);
                            break;
                        case "Catalog":
                            _main.CurrentView = new CatalogPageViewModel(_main);
                            break;
                        case "Profile":
                            _main.CurrentView = new ProfilePageViewModel(_main);
                            break;
                        case "Login":
                            _main.CurrentView = new LoginPageViewModel(_main);
                            break;
                        case "Registration":
                            _main.CurrentView = new RegistrationPageViewModel(_main);
                            break;
                    }
                });
        }
    }
}
