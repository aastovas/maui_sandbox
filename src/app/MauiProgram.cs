using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Markup;
using Sandbox.Services;
using Sandbox.ViewModels;
using Sandbox.Views;
using Microsoft.Extensions.Logging;
using MudBlazor.Services;

namespace Sandbox;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .UseMauiCommunityToolkitMarkup()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("Font Awesome 7 Free-Regular-400.otf", "FaRegular");
                fonts.AddFont("Font Awesome 7 Brands-Regular-400.otf", "FaBrands");
                fonts.AddFont("Font Awesome 7 Free-Solid-900.otf", "FaSolid");
            });

        builder.Services.AddMauiBlazorWebView();
        builder.Services.AddMudServices();

        builder.Services.AddSingleton<INativeNavigationService, ShellNavigationService>();

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

        builder.Services.AddTransient<MainPage>();
        builder.Services.AddTransient<MauiPageViewModel>()
                        .AddTransient<MauiPage>();
        builder.Services.AddTransient<HistoryPage>();

        return builder.Build();
    }
}
