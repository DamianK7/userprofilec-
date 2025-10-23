using Avalonia.Controls;
using Avalonia.ReactiveUI;
using userprofile.ViewModels;

namespace userprofile.Views;

public partial class MainWindow : ReactiveWindow<MainWindowViewModel>
{
    public MainWindow()
    {
        InitializeComponent();
    }
}