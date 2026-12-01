using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using BookTrack.ViewModels;

namespace BookTrack.Views
{
    public partial class AddMagazineWindow : Window
    {
        public AddMagazineWindow()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public void InitializeLibrary(Library library)
        {
            var viewModel = new AddMagazineViewModel(library);

            viewModel.CloseRequested += CloseWindow;
            DataContext = viewModel;
        }

        private void CloseWindow()
        {
            this.Close();
        }
    }
}
