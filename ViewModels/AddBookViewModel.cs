using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.ComponentModel.DataAnnotations;
using System;

namespace BookTrack.ViewModels
{
    public partial class AddBookViewModel : ObservableValidator
    {
        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Введите название книги")]
        private string _title = string.Empty;
        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Введите автора")]
        private string _author = string.Empty;
        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Введите количество страниц")]
        [RegularExpression(@"^[1-9]\d*$", ErrorMessage = "Введите целое положительное число")]
        private string _numberOfPages = string.Empty;
        [ObservableProperty]
        private string _genre = string.Empty;
        [ObservableProperty]
        private string _isbn = string.Empty;
        private readonly Library _library;
        public  event Action? CloseRequested;


        public AddBookViewModel(Library library)
        {
            _library = library;
        }

        [RelayCommand]
        public void AddBook()
        {
            ValidateAllProperties();

            if (HasErrors)
                return;

            if (Genre.Equals(string.Empty))
                Genre = "Без жанра";

            if (Isbn.Equals(string.Empty))
                Isbn = "Неизвестно";

            _library.AddItem(new Book(Title, Author, int.Parse(NumberOfPages), Genre, Isbn));
            CloseRequested?.Invoke();
        }
        [RelayCommand]
        public void CloseWindowView()
        {
            CloseRequested?.Invoke();
        }
    }
}