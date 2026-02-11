using Avalonia.Controls;
using Avalonia.Platform.Storage;
using ProjectPromptAI.Desktop.ViewModels;
using System;
using System.Linq;

namespace ProjectPromptAI.Desktop.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        if (DataContext is MainViewModel vm)
        {
            // Unsubscribe to avoid leaks if ViewModel changes (rare in main window but good practice)
            vm.RequestFolderSelection -= OnRequestFolderSelection;
            vm.RequestFolderSelection += OnRequestFolderSelection;
            
            vm.RequestCopy -= OnRequestCopy;
            vm.RequestCopy += OnRequestCopy;
        }
    }

    private async void OnRequestFolderSelection()
    {
        if (DataContext is not MainViewModel vm) return;

        var folders = await StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = "Select Project Folder",
            AllowMultiple = false
        });

        if (folders.Count == 1)
        {
            // Use TryGetLocalPath() if available, or just Path.LocalPath
            // Avalonia StorageProvider returns IStorageFolder
            // We need string path for our logic
            var path = folders[0].Path.LocalPath; 
            vm.SetProjectPath(path);
        }
    }

    private async void OnRequestCopy(string text)
    {
        var clipboard = TopLevel.GetTopLevel(this)?.Clipboard;
        if (clipboard != null)
        {
            await clipboard.SetTextAsync(text);
        }
    }
}
