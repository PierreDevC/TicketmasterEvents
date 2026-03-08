using TicketmasterEvents.Views;

namespace TicketmasterEvents;

public partial class App : Application
{
    public App(EventsPage eventsPage)
    {
        InitializeComponent();
        MainPage = new NavigationPage(eventsPage);
    }
}