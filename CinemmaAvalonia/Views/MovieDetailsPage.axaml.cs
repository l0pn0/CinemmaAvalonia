using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace CinemmaAvalonia.Views;

public partial class MovieDetailsPage : UserControl
{
    public MovieDetailsPage()
    {
        InitializeComponent();
    }
    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}