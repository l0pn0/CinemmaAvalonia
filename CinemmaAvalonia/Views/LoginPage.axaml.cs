using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace CinemmaAvalonia.Views;

public partial class LoginPage : UserControl
{
    public LoginPage()
    {
        InitializeComponent();
    }
    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}