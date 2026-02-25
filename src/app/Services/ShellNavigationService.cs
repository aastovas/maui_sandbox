namespace Sandbox.Services;

public class ShellNavigationService(IServiceProvider serviceProvider) : INativeNavigationService
{
    private readonly IServiceProvider _serviceProvider = serviceProvider;

    public Task GoToAsync(string route) =>
        // Ensure Shell navigation runs on the UI thread
        MainThread.InvokeOnMainThreadAsync(() => Shell.Current.GoToAsync(route));
}
