using CommunityToolkit.Mvvm.ComponentModel;

namespace Sandbox.ViewModels;

public partial class BaseViewModel : ObservableObject, IBaseViewModel
{
    private bool _isBusy = false;
    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    private bool _loaded = false;
    public bool Loaded
    {
        get => _loaded;
        set => SetProperty(ref _loaded, value);
    }
}
