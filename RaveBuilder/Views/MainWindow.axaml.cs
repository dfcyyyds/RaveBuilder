using Avalonia.Controls;
using RaveBuilder.ViewModels;

namespace RaveBuilder.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
