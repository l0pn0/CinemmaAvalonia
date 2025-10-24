using System.Linq;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Data.Core;
using Avalonia.Data.Core.Plugins;
using Avalonia.Markup.Xaml;
using Avalonia.ReactiveUI;          
using ReactiveUI;                  
using CinemmaAvalonia.Services;
using CinemmaAvalonia.ViewModels;
using CinemmaAvalonia.Views;

namespace CinemmaAvalonia
{
    public partial class App : Application
    {
        public static ApiService ApiService { get; private set; } = null!;

        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            RxApp.MainThreadScheduler = AvaloniaScheduler.Instance;

            ApiService = new ApiService();

            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow = new MainWindow
                {
                    DataContext = new MainWindowViewModel()
                };
            }

            base.OnFrameworkInitializationCompleted();
        }
    }
}
