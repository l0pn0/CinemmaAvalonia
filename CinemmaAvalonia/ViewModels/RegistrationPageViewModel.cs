using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive;
using System.Text;
using System.Threading.Tasks;

namespace CinemmaAvalonia.ViewModels
{
    public class RegistrationPageViewModel : NavigationViewModel
    {
        private string _name = string.Empty;
        private string _email = string.Empty;
        private string _password = string.Empty;
        private string _confirmPassword = string.Empty;
        private string _errorMessage = string.Empty;

        public string Name
        {
            get => _name;
            set => this.RaiseAndSetIfChanged(ref _name, value);
        }

        public string Email
        {
            get => _email;
            set => this.RaiseAndSetIfChanged(ref _email, value);
        }

        public string Password
        {
            get => _password;
            set => this.RaiseAndSetIfChanged(ref _password, value);
        }

        public string ConfirmPassword
        {
            get => _confirmPassword;
            set => this.RaiseAndSetIfChanged(ref _confirmPassword, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => this.RaiseAndSetIfChanged(ref _errorMessage, value);
        }

        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

        public ReactiveCommand<Unit, Unit> RegisterCommand { get; }
        public ReactiveCommand<Unit, Unit> BackToLoginCommand { get; }

        public RegistrationPageViewModel(MainWindowViewModel main) : base(main)
        {
            RegisterCommand = ReactiveCommand.Create(() =>
            {
                if (string.IsNullOrWhiteSpace(Name) ||
                    string.IsNullOrWhiteSpace(Email) ||
                    string.IsNullOrWhiteSpace(Password))
                {
                    ErrorMessage = "⚠ Все поля должны быть заполнены.";
                    this.RaisePropertyChanged(nameof(HasError));
                    return;
                }

                if (Password != ConfirmPassword)
                {
                    ErrorMessage = "⚠ Пароли не совпадают.";
                    this.RaisePropertyChanged(nameof(HasError));
                    return;
                }

                Console.WriteLine($"✅ Новый пользователь зарегистрирован: {Name}, {Email}");

                // ✅ исправлено: обращаемся к команде навигации через Navigation
                _main?.Navigation.NavigateToLoginCommand.Execute().Subscribe();
            });

            BackToLoginCommand = ReactiveCommand.Create(() =>
            {
                // ✅ исправлено: обращаемся к команде навигации через Navigation
                _main?.Navigation.NavigateToLoginCommand.Execute().Subscribe();
            });
        }
    }
}
