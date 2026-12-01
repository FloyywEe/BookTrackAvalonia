using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.ComponentModel.DataAnnotations;

namespace BookTrack.ViewModels
{
    public partial class AddComicViewModel : ObservableValidator
    {
        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Введите название комикса")]
        private string _title = string.Empty;
        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Введите иллюстратора")]
        private string _illustrator = string.Empty;
        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Введите номер комикса")]
        [RegularExpression(@"^[1-9]\d*$", ErrorMessage = "Введите целое положительное число")]
        private string _number = string.Empty;
        private readonly Library _library;
        public event Action? CloseRequested;

        public AddComicViewModel(Library library)
        {
            _library = library;
        }

        [RelayCommand]
        public void AddComic()
        {
            ValidateAllProperties();

            if (HasErrors)
                return;

            _library.AddItem(new Comic(Title, Illustrator, int.Parse(Number)));
            CloseRequested?.Invoke();
        }

        [RelayCommand]
        public void CloseWindowView()
        {
            CloseRequested?.Invoke();
        }
    }
}
