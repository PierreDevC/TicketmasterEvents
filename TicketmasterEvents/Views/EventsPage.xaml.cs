using TicketmasterEvents.ViewModels;

namespace TicketmasterEvents.Views;

public partial class EventsPage : ContentPage
{
	private readonly EventsViewModel _viewModel;
	public EventsPage(EventsViewModel viewModel)
	{
		InitializeComponent();
		_viewModel = viewModel;
		BindingContext = _viewModel;
    }

    protected override void OnAppearing()
	{
		base.OnAppearing();
		if(_viewModel.Events.Count == 0 && !_viewModel.IsBusy)
		{
			_viewModel.LoadEventsCommand.Execute(null);
        }
    }
}