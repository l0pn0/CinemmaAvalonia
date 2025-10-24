using Avalonia.Threading;
using CinemmaAvalonia.Models;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive;
using System.Text;
using System.Threading.Tasks;

namespace CinemmaAvalonia.ViewModels
{
    internal class LoginPageViewModel : NavigationViewModel
    {
        private string _email = string.Empty;
        private string _password = string.Empty;
        private bool _rememberMe = false;
        private string _errorMessage = string.Empty;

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

        public bool RememberMe
        {
            get => _rememberMe;
            set => this.RaiseAndSetIfChanged(ref _rememberMe, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set
            {
                this.RaiseAndSetIfChanged(ref _errorMessage, value);
                this.RaisePropertyChanged(nameof(HasError));
            }
        }

        public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

        public ReactiveCommand<Unit, Unit> LoginCommand { get; }
        public ReactiveCommand<Unit, Unit> RegisterCommand { get; }
        public ReactiveCommand<Unit, Unit> ForgotPasswordCommand { get; }

        // ✅ Основной конструктор
        public LoginPageViewModel(MainWindowViewModel main) : base(main)
        {
            // Команда входа
            LoginCommand = ReactiveCommand.CreateFromTask(LoginAsync);

            // Команда регистрации
            RegisterCommand = ReactiveCommand.Create(() =>
            {
                _main.Navigation.NavigateToRegistrationCommand.Execute().Subscribe();
            });

            // Команда восстановления пароля
            ForgotPasswordCommand = ReactiveCommand.Create(() =>
            {
                ErrorMessage = "Жопа.";
            });
        }

        private async Task LoginAsync()
        {
            ErrorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Введите email и пароль.";
                return;
            }

            try
            {
                var dto = new LoginDto
                {
                    Email = Email,
                    Password = Password
                };

                var response = await App.ApiService.LoginAsync(dto);

                if (response.IsSuccessStatusCode)
                {
                    // 🔹 просто вызываем команду — она уже безопасна
                    _main?.Navigation.NavigateToHomeCommand.Execute().Subscribe();
                }
                else
                {
                    var error = await response.Content.ReadAsStringAsync();
                    ErrorMessage = $"Ошибка входа: {response.StatusCode}\n{error}";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка соединения: {ex.Message}";
            }
        }


    }
}
