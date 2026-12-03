using System;
using ReactiveUI;
using ReactiveUI.Validation.Helpers;
using ReactiveUI.SourceGenerators;
using ReactiveUI.Validation.Extensions;
using ReactiveUI.Binding;
using ReactiveUI.Primitives;

namespace BookTrack.ViewModels
{
    public partial class AddBookViewModel : ReactiveValidationObject
    {
        [Reactive]
        private string _title = string.Empty;
        [Reactive]
        private string _author = string.Empty;
        [Reactive]
        private string _numberOfPages = string.Empty;
        [Reactive]
        private string _genre = string.Empty;
        [Reactive]
        private string _isbn = string.Empty;
        private readonly Library _library;
        public  event Action? CloseRequested;
        public ReactiveCommand<RxVoid, RxVoid> AddBookCommand { get; }
        public AddBookViewModel(Library library)
        {
            _library = library;

            this.ValidationRule(
                vm => vm.Title,
                title => !string.IsNullOrWhiteSpace(title),
                "Введите название книги"
                );

            this.ValidationRule(
                vm => vm.Author,
                author => !string.IsNullOrWhiteSpace(author),
                "Введите автора"
                );

            this.ValidationRule(
                vm => vm.NumberOfPages,
                numberOfPages => !string.IsNullOrWhiteSpace(numberOfPages)
                    ? int.TryParse(numberOfPages, out int result) && result > 0
                    : false,
                numberOfPages => string.IsNullOrWhiteSpace(numberOfPages)
                    ? "Введите количество страниц"
                    : "Введите целое положительное число"
                );

            var canExecute = this.WhenAnyValueUnsafe(vm => vm.HasErrors)
                .Select(x => !x);

            AddBookCommand = ReactiveCommand.Create(AddBook, canExecute);
        }

        public void AddBook()
        {
            if (string.IsNullOrWhiteSpace(Genre))
                Genre = "Без жанра";

            if (string.IsNullOrWhiteSpace(Isbn))
                Isbn = "Неизвестно";

            _library.AddItem(new Book(Title, Author, int.Parse(NumberOfPages), Genre, Isbn));
            CloseRequested?.Invoke();
        }

        [ReactiveCommand]
        public void CloseWindowView()
        {
            CloseRequested?.Invoke();
        }
    }
}