using System.Collections.ObjectModel;
using ReactiveUI;
using ReactiveUI.Fody.Helpers;
using userprofile.Models;

namespace userprofile.ViewModels;

public class MainWindowViewModel : ViewModelBase
{
    

    [Reactive] public string Name { get; set; } = "Init value";

    [Reactive] public Title Title { get; set; } = Title.None;
    
    [Reactive] public bool AcceptNewsLetter { get; set; } = true;
    
    [Reactive] public double Progress { get; set; } = 0.0;
    
    [Reactive] public string? SelectedCountry  { get; set; } = null;

    public ObservableCollection<string> Countries { get; } =
    [
        "Poland", "Germany", "United Kingdom", "France"
    ];

}