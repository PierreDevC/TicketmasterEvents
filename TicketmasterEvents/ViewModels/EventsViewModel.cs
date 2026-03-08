using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using TicketmasterEvents.Models;
using TicketmasterEvents.Services;


namespace TicketmasterEvents.ViewModels;
public class EventsViewModel : BaseViewModel
{
    private readonly ITicketmasterService _ticketmasterService;

    // Collection d'événements à afficher dans la vue
    public ObservableCollection<Event> Events { get; } = new();

    // Segments de recherche (All, Music, Sports, etc.) avec leur ID pour l'API Ticketmaster
    public ObservableCollection<SegmentCategory> Segments { get; } = new();

    // Liste des villes canadiennes pour le filtre de recherche
    public List<string> Cities { get; } = new()
    {
        "Montréal", "Toronto", "Vancouver", "Calgary", "Edmonton",
        "Ottawa", "Winnipeg", "Québec City", "Hamilton", "Kitchener",
        "London", "Halifax", "Victoria", "Oshawa", "Windsor",
        "Saskatoon", "Regina", "St. Catharines", "St. John's", "Kelowna",
        "Barrie", "Sherbrooke", "Guelph", "Abbotsford", "Kingston",
        "Trois-Rivières", "Moncton", "Chicoutimi", "Red Deer", "Lethbridge",
        "Kamloops", "Sudbury", "Thunder Bay", "Fredericton", "Charlottetown",
        "Drummondville", "Saint John", "North Bay", "Peterborough", "Nanaimo"
    };

    private string _selectedCity = "Montréal"; // ville par défaut
    public string SelectedCity
    {
        get => _selectedCity;
        set
        {
            if (SetProperty(ref _selectedCity, value))
            {
                LoadEventsCommand.Execute(null);
            }
        }
    }
    
    // Commandes pour charger les événements, sélectionner un segment et ouvrir un événement
    public ICommand LoadEventsCommand { get; }

    // commande pour sélectionner un segment de recherche (All, Music, Sports, etc.)
    public ICommand SelectSegmentCommand { get; }
    
    // commande pour ouvrir un événement dans le navigateur
    public ICommand OpenEventCommand { get; }

    // constructeur qui initialise les services et les commandes
    public EventsViewModel(ITicketmasterService ticketmasterService)
    {
        _ticketmasterService = ticketmasterService;

        LoadEventsCommand = new Command(async () => await LoadEventsAsync());
        SelectSegmentCommand = new Command<SegmentCategory>(SelectSegment);
        OpenEventCommand = new Command<Event>(async (e) => await OpenEventAsync(e));

        InitializeSegments();
    }
    
    // méthode pour initialiser les segments de recherche avec leurs IDs pour l'API Ticketmaster
    private void InitializeSegments()
    {
        var categories = new List<SegmentCategory>
        {
            new() { Name = "All", SegmentId = "", IsSelected = true },
            new() { Name = "Music", SegmentId = "KZFzniwnSyZfZ7v7nJ" },
            new() { Name = "Sports", SegmentId = "KZFzniwnSyZfZ7v7nE" },
            new() { Name = "Arts & Theatre", SegmentId = "KZFzniwnSyZfZ7v7na" },
            new() { Name = "Film", SegmentId = "KZFzniwnSyZfZ7v7nn" },
            new() { Name = "Miscellaneous", SegmentId = "KZFzniwnSyZfZ7v7n1" },
            new() { Name = "Family", SegmentId = "KZFzniwnSyZfZ7v7nl" }
        };

        foreach (var cat in categories)
        {
            Segments.Add(cat);
        }       
    }

    private void SelectSegment(SegmentCategory selectedSegment)
    {
        if (selectedSegment == null)
        {
            return;
        }

        foreach (var segment in Segments)
        {
            segment.IsSelected = (segment.Name == selectedSegment.Name);
        }

        LoadEventsCommand.Execute(null);
    }

    private async Task LoadEventsAsync()
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;
        ErrorMessage = string.Empty;
        Events.Clear();

        try
        {
            var selectedSegment = Segments.FirstOrDefault(s => s.IsSelected)?.Name;
            var events = await _ticketmasterService.GetEventsAsync(segmentName: selectedSegment, city: SelectedCity);

            foreach (var ev in events)
            {
                Events.Add(ev);
            }

            if (Events.Count == 0)
            {
                ErrorMessage = "Pas d'événements trouvés.";
            }
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task OpenEventAsync(Event ev)
    {
        if (ev != null && !string.IsNullOrEmpty(ev.Url))
        {
            await Launcher.Default.OpenAsync(ev.Url);
        }
    }
}
