using ReactiveUI;
using System;
using System.Reactive;
using System.Reactive.Linq;

namespace CinemmaAvalonia.ViewModels
{
    public partial class MainWindowViewModel : ReactiveObject
    {
        private object _currentView;

        // Публичное свойство навигации — используется для биндов в XAML
        public NavigationViewModel Navigation { get; }

        public object CurrentView
        {
            get => _currentView;
            set => this.RaiseAndSetIfChanged(ref _currentView, value);
        }

        // 🔹 Проброшенные команды навигации
        public ReactiveCommand<Unit, Unit> NavigateToHomeCommand => Navigation.NavigateToHomeCommand;
        public ReactiveCommand<Unit, Unit> NavigateToCatalogCommand => Navigation.NavigateToCatalogCommand;
        public ReactiveCommand<Unit, Unit> NavigateToProfileCommand => Navigation.NavigateToProfileCommand;
        public ReactiveCommand<Unit, Unit> NavigateToLoginCommand => Navigation.NavigateToLoginCommand;
        public ReactiveCommand<Unit, Unit> NavigateToRegistrationCommand => Navigation.NavigateToRegistrationCommand;

        public MainWindowViewModel()
        {
            // ✅ Инициализируем навигацию и передаём себя
            Navigation = new NavigationViewModel(this);

            // ✅ Стартовая страница — логин
            CurrentView = new LoginPageViewModel(this);

            // ⚠️ Здесь подписка не нужна, она уже делается внутри NavigationViewModel
        }
    }
}
