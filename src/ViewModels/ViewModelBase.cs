using CommunityToolkit.Mvvm.ComponentModel;

namespace ParaisoLauncher.ViewModels;

/// <summary>
/// Base class for all view models. Inherits change notification from
/// CommunityToolkit's <see cref="ObservableObject"/>.
/// </summary>
public abstract class ViewModelBase : ObservableObject
{
    /// <summary>Called when the page becomes visible; override to load data.</summary>
    public virtual Task OnActivatedAsync() => Task.CompletedTask;
}
