using System;

using Avalonia;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;

using PCUsageTracker.Services;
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

    private async void OnExportClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not MainWindowViewModel vm) return;
        try
        {
            var (from, toExclusive) = vm.GetShownRange();
            var file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                Title = "Export usage",
                SuggestedFileName = $"usage-{from:yyyy-MM-dd}-to-{toExclusive.AddDays(-1):yyyy-MM-dd}",
                DefaultExtension = "csv",
                FileTypeChoices = [new FilePickerFileType("CSV file") { Patterns = ["*.csv"] }],
            });
            if (file is null) return; // cancelled

            await using var stream = await file.OpenWriteAsync();
            vm.Export(stream, from, toExclusive);
        }
        catch (Exception ex)
        {
            Log.Error("Could not export usage data", ex);
        }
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
