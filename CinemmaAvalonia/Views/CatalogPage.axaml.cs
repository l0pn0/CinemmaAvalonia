using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;

namespace CinemmaAvalonia.Views;

public partial class CatalogPage : UserControl
{
    public CatalogPage()
    {
        InitializeComponent();
    }
    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }
}