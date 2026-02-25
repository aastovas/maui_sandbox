namespace Sandbox.Services;

public interface INativeNavigationService
{
    Task GoToAsync(string route);
}
