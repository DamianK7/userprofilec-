using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Linq;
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
    
    [Reactive] public int ScooterAccidents {get; set;} = 0;
    public ReactiveCommand<Unit, Unit> AddAccidentCommand { get; }
    public ReactiveCommand<Unit, Unit> ShowSummaryCommand { get; }
    public Interaction<MainWindowViewModel, Unit> ShowSummaryWindow { get; } = new();

    public MainWindowViewModel()
    {
        var canAddAccident = this.WhenAnyValue(x => x.ScooterAccidents)
            .Select(acc => acc < 10);

        AddAccidentCommand = ReactiveCommand.Create(
            () => { ScooterAccidents++; },
            canAddAccident
        );
    }
}