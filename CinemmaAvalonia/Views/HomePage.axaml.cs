using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace CinemmaAvalonia.Views;

public partial class HomePage : UserControl
{
    public HomePage()
    {
        InitializeComponent();
    }
    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}