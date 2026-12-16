using Avalonia.Controls;
using Avalonia.Platform.Storage;
using BookTrack.ViewModels;
using System;

namespace BookTrack.Views;

public partial class MainWindow : Window
{
    private Library _library = null!;
    private MainViewModel? _viewModel;
    public MainWindow()
    {
        InitializeComponent();
    }

    public void InitializeLibrary(Library library, MainViewModel viewModel)
    {
        _viewModel = viewModel;
        _library = library;
        DataContext = _viewModel;
        _viewModel.AddBookWindowRequested += OpenAddBookWindow;
        _viewModel.AddMagazineWindowRequested += OpenAddMagazineWindow;
        _viewModel.AddComicWindowRequested += OpenAddComicWindow;
        _viewModel.ExportLibraryRequested += OpenExportFilePickerWindow;
        _viewModel.ImportLibraryRequested += OpenImportFilePickerWindow;
    }

    private async void OpenAddBookWindow()
    {
        var window = new AddBookWindow();
        window.InitializeLibrary(_library);

        await window.ShowDialog(this);
    }

    private async void OpenAddMagazineWindow()
    {
        var window = new AddMagazineWindow();
        window.InitializeLibrary(_library);

        await window.ShowDialog(this);
    }

    private async void OpenAddComicWindow()
    {
        var window = new AddComicWindow();
        window.InitializeLibrary(_library);

        await window.ShowDialog(this);
    }

    private async void OpenExportFilePickerWindow()
    {
        var file = await StorageProvider.SaveFilePickerAsync(
            new FilePickerSaveOptions
            {
                Title = "Экспорт библиотеки",
                SuggestedFileName = "Library.json",
                FileTypeChoices =
                [
                    new FilePickerFileType("JSON")
                    {
                        Patterns = ["*.json"]
                    }
                ]
            });

        if (file == null)
            return;

        await using var stream = await file.OpenWriteAsync();
        _library.Export(stream);
    }

    private async void OpenImportFilePickerWindow()
    {
        var files = await StorageProvider.OpenFilePickerAsync(
            new FilePickerOpenOptions
            {
                Title = "Импорт библиотеки",
                AllowMultiple = false,
                FileTypeFilter =
                [
                    new FilePickerFileType("JSON")
                    {
                        Patterns = ["*.json"]
                    }
                ]
            });

        if (files.Count == 0)
            return;

        var file = files[0];

        await using var stream = await file.OpenReadAsync();
        _library.Import(stream);
    }

    protected override void OnClosed(EventArgs e)
    {
        if(_viewModel != null)
        {
            _viewModel.AddBookWindowRequested -= OpenAddBookWindow;
            _viewModel.AddComicWindowRequested -= OpenAddComicWindow;
            _viewModel.AddMagazineWindowRequested -= OpenAddMagazineWindow;
            _viewModel.ExportLibraryRequested -= OpenExportFilePickerWindow;
            _viewModel.ImportLibraryRequested -= OpenImportFilePickerWindow;
            _viewModel.Dispose();
            _viewModel = null;
        }

        base.OnClosed(e);
    }
}