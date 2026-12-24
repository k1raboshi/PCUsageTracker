using Avalonia;
using Avalonia.Controls;

using PCUsageTracker.ViewModels;
namespace PCUsageTracker.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        if (e.CloseReason == WindowCloseReason.WindowClosing)
        {
            e.Cancel = true;
            Hide();
        }
        base.OnClosing(e);
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        if ((change.Property == IsVisibleProperty || change.Property == WindowStateProperty)
            && DataContext is MainWindowViewModel vm)
        {
            vm.IsVisible = IsVisible && WindowState != WindowState.Minimized;
        }
    }
}
