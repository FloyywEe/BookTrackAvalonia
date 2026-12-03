using ReactiveUI.Validation.Extensions;
using ReactiveUI.SourceGenerators;
using ReactiveUI.Validation.Helpers;
using System;
using ReactiveUI.Binding;
using ReactiveUI;
using ReactiveUI.Primitives;

namespace BookTrack.ViewModels
{
    public partial class AddMagazineViewModel : ReactiveValidationObject
    {
        [Reactive]
        private string _title = string.Empty;
        [Reactive]
        private string _issueNumber = string.Empty;
        [Reactive]
        private DateTimeOffset _releaseDate = DateTimeOffset.Now.Date;
        [Reactive]
        private DateTimeOffset _maxDate = DateTimeOffset.Now.Date;
        [Reactive]
        private DateTimeOffset _minDate = DateTimeOffset.Parse("2000-01-01");
        public event Action? CloseRequested;
        private readonly Library _library;
        public ReactiveCommand<RxVoid, RxVoid> AddMagazineCommand { get;  }

        public AddMagazineViewModel(Library library)
        {
            _library = library;

            this.ValidationRule(
                vm => vm.Title,
                title => !string.IsNullOrWhiteSpace(title),
                "Введите название журнала"
                );

            this.ValidationRule(
                vm => vm.IssueNumber,
                number => !string.IsNullOrWhiteSpace(number)
                    ? int.TryParse(number, out int result) && result > 0
                    : false,
                number => string.IsNullOrWhiteSpace(number)
                    ? "Введите номер выпуска"
                    : "Введите целое положительное число"
            );

            var canExecute = this.WhenAnyValueUnsafe(vm => vm.HasErrors)
                .Select(x => !x);

            AddMagazineCommand = ReactiveCommand.Create(AddMagazine, canExecute);
        }

        public void AddMagazine()
        {
            _library.AddItem(new Magazine(Title, int.Parse(IssueNumber), ReleaseDate.DateTime));
            CloseRequested?.Invoke();
        }

        [ReactiveCommand]
        public void CloseWindowView()
        {
            CloseRequested?.Invoke();
        }
    }
}
