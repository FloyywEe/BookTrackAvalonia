using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.ComponentModel.DataAnnotations;

namespace BookTrack.ViewModels
{
    public partial class AddMagazineViewModel : ObservableValidator
    {
        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage ="Введите название журнала")]
        private string _title = string.Empty;
        [ObservableProperty]
        [NotifyDataErrorInfo]
        [Required(ErrorMessage = "Введите номер выпуска")]
        [RegularExpression(@"^[1-9]\d*$", ErrorMessage = "Введите целое положительное число")]
        private string _issueNumber = string.Empty;
        [ObservableProperty]
        private DateTimeOffset _releaseDate = DateTimeOffset.Now.Date;
        [ObservableProperty]
        private DateTimeOffset _maxDate = DateTimeOffset.Now.Date;
        [ObservableProperty]
        private DateTimeOffset _minDate = DateTimeOffset.Parse("2000-01-01");
        public event Action? CloseRequested;
        private readonly Library _library;

        public AddMagazineViewModel(Library library)
        {
            _library = library;
        }

        [RelayCommand]
        public void AddMagazine()
        {
            ValidateAllProperties();

            if (HasErrors)
                return;

            _library.AddItem(new Magazine(Title, int.Parse(IssueNumber), ReleaseDate.DateTime));
            CloseRequested?.Invoke();
        }
        [RelayCommand]
        public void CloseWindowView()
        {
            CloseRequested?.Invoke();
        }
    }
}
