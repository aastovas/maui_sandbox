using Sandbox.Services;
using Sandbox.ViewModels;

namespace Sandbox.Views;

public partial class MauiPage : ContentPage
{
    private readonly INativeNavigationService _shellNavigationService;
    private readonly MauiPageViewModel _vm;

    public MauiPage(MauiPageViewModel vm, INativeNavigationService shellNavigationService)
    {
        _shellNavigationService = shellNavigationService;
        _vm = vm;

        InitializeComponent();
        NavigationPage.SetHasNavigationBar(this, false);
        BindingContext = vm;
    }
}
