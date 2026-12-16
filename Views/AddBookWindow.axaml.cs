using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using BookTrack.ViewModels;
using System;

namespace BookTrack.Views;

public partial class AddBookWindow : Window
{
    private AddBookViewModel? _viewModel;

    public AddBookWindow()
    {
        InitializeComponent();

    }
    public void InitializeLibrary(Library library)
    {
        _viewModel = new AddBookViewModel(library);
        _viewModel.CloseRequested += CloseWindow;
        DataContext = _viewModel;
    }
    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void CloseWindow()
    {
        this.Close();
    }

    protected override void OnClosed(EventArgs e)
    {
        if(_viewModel != null)
        {
            _viewModel.CloseRequested -= CloseWindow;
            _viewModel.Dispose();
            _viewModel = null;
        }

        base.OnClosed(e);
    }
}