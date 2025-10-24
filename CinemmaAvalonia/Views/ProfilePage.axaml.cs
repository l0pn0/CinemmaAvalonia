using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace CinemmaAvalonia.Views;

public partial class ProfilePage : UserControl
{
    public ProfilePage()
    {
        InitializeComponent();
    }
    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}