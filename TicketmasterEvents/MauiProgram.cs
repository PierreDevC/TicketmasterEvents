using Microsoft.Extensions.Logging;
using TicketmasterEvents.Services;
using TicketmasterEvents.ViewModels;
using TicketmasterEvents.Views;

namespace TicketmasterEvents
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                })
                .ConfigureMauiHandlers(handlers =>
                {
#if WINDOWS
                    handlers.AddHandler<Picker, Microsoft.Maui.Handlers.PickerHandler>();
                    Microsoft.Maui.Handlers.PickerHandler.Mapper.AppendToMapping("NoBorderPicker", (handler, view) =>
                    {
                        if (handler.PlatformView is Microsoft.UI.Xaml.Controls.ComboBox comboBox)
                        {
                            comboBox.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
                            comboBox.Padding = new Microsoft.UI.Xaml.Thickness(8, 4, 8, 4);
                        }
                    });
#elif ANDROID
                    Microsoft.Maui.Handlers.PickerHandler.Mapper.AppendToMapping("NoBorderPicker", (handler, view) =>
                    {
                        if (handler.PlatformView is Android.Widget.EditText editText)
                        {
                            editText.SetBackgroundColor(Android.Graphics.Color.Transparent);
                        }
                    });
#endif
                });

#if DEBUG
    		builder.Logging.AddDebug();

#endif
            builder.Services.AddSingleton<HttpClient>();
            builder.Services.AddSingleton<ITicketmasterService, TicketmasterService>();

            builder.Services.AddTransient<EventsViewModel>();
            builder.Services.AddTransient<EventsPage>();

            return builder.Build();
        }
    }
}
