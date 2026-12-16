using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using BookTrack.ViewModels;
using System;

namespace BookTrack.Views
{
    public partial class AddComicWindow : Window
    {
        private AddComicViewModel? _viewModel;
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
            _viewModel = new AddComicViewModel(library);

            _viewModel.CloseRequested += CloseWindow;
            DataContext = _viewModel;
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
}
