using System;
using ReactiveUI;
using ReactiveUI.SourceGenerators;
using ReactiveUI.Validation.Extensions;
using ReactiveUI.Validation.Helpers;
using ReactiveUI.Binding;
using ReactiveUI.Primitives;

namespace BookTrack.ViewModels
{
    public partial class AddComicViewModel : ReactiveValidationObject
    {
        [Reactive]
        private string _title = string.Empty;
        [Reactive]
        private string _illustrator = string.Empty;
        [Reactive]
        private string _number = string.Empty;
        private readonly Library _library;
        public event Action? CloseRequested;
        public ReactiveCommand<RxVoid, RxVoid> AddComicCommand { get; }

        public AddComicViewModel(Library library)
        {
            _library = library;

            this.ValidationRule(
                vm => vm.Title,
                title => !string.IsNullOrWhiteSpace(title),
                "Введите название комикса"
                );

            this.ValidationRule(
                vm => vm.Illustrator,
                illustrator => !string.IsNullOrWhiteSpace(illustrator),
                "Введите иллюстратора"
                );

            this.ValidationRule(
                vm => vm.Number,
                number => !string.IsNullOrWhiteSpace(number)
                    ? int.TryParse(number, out int result) && result > 0
                    : false,
                number => string.IsNullOrWhiteSpace(number)
                    ? "Введите номер комикса"
                    : "Введите целое положительное число"
                );

            var canExecute = this.WhenAnyValueUnsafe(vm => vm.HasErrors)
                .Select(x => !x);

            AddComicCommand = ReactiveCommand.Create(AddComic, canExecute);
        }

        public void AddComic()
        {
            _library.AddItem(new Comic(Title, Illustrator, int.Parse(Number)));
            CloseRequested?.Invoke();
        }

        [ReactiveCommand]
        public void CloseWindowView()
        {
            CloseRequested?.Invoke();
        }
    }
}
