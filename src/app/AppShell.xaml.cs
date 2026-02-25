
using Sandbox.Views;

namespace Sandbox;

public partial class AppShell : Shell
{
    public Dictionary<string, Type> Routes { get; private set; } = [];

    public AppShell()
	{
		InitializeComponent();
        RegisterRoutes();
    }

    void RegisterRoutes()
    {
        Routes.Add(nameof(MainPage), typeof(MainPage));
        Routes.Add(nameof(HistoryPage), typeof(HistoryPage));
        Routes.Add(nameof(MauiPage), typeof(MauiPage));

        foreach (var item in Routes)
        {
            Routing.RegisterRoute(item.Key, item.Value);
        }
    }
}
