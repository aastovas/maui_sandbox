using CommunityToolkit.Mvvm.Input;
using Sandbox.Services;

namespace Sandbox.ViewModels;

public partial class MauiPageViewModel(INativeNavigationService shellNavigationService) : BaseViewModel
{
    private readonly INativeNavigationService _shellNavigationService = shellNavigationService;

    [RelayCommand]
    private async Task NavigateToHomeAsync(object obj)
        => await _shellNavigationService.GoToAsync($"//MainPage");
}
