using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using BookTrack.ViewModels;

namespace BookTrack.Views;

public partial class AddBookWindow : Window
{
    public AddBookWindow()
    {
        InitializeComponent();

    }
    public void InitializeLibrary(Library library)
    {
        var viewModel = new AddBookViewModel(library);
        viewModel.CloseRequested += CloseWindow;
        DataContext = viewModel;
    }
    private void InitializeComponent()
    {
        AvaloniaXamlLoader.Load(this);
    }

    private void CloseWindow()
    {
        this.Close();
    }
}