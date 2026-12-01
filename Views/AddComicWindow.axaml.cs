using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using BookTrack.ViewModels;

namespace BookTrack.Views
{
    public partial class AddComicWindow : Window
    {
        public AddComicWindow()
        {
            InitializeComponent();
        }
        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }
        public void InitializeLibrary(Library library)
        {
            var viewModel = new AddComicViewModel(library);

            viewModel.CloseRequested += CloseWindow;
            DataContext = viewModel;
        }
        private void CloseWindow()
        {
            this.Close();
        }
    }
}
