using System;
using System.Reactive;
using ReactiveUI;
using ReactiveUI.SourceGenerators;
using ReactiveUI.Binding;
using System.Reactive.Linq;

namespace BookTrack.ViewModels
{
    public partial class AddBookViewModel : ReactiveObject
    {
        [Reactive]
        public partial string Title { get; set; } = string.Empty;
        [Reactive]
        public partial string Author { get; set; } = string.Empty;
        [Reactive]
        public partial string NumberOfPages { get; set; } = string.Empty;
        [Reactive]
        public partial string Genre { get; set; } = string.Empty;
        [Reactive]
        public partial string Isbn { get; set; } = string.Empty;
        private readonly Library _library;
        public  event Action? CloseRequested;
        [Reactive]
        public partial bool CanAddBook { get; set; }
        public ReactiveCommand<Unit, Unit> AddBookCommand { get; }
        public AddBookViewModel(Library library)
        {
            _library = library;

            this.WhenAnyValueUnsafe(vm => vm.Title)
                .CombineLatest(
                    this.WhenAnyValueUnsafe(vm => vm.Author),
                    this.WhenAnyValueUnsafe(vm => vm.NumberOfPages),
                    (title, author, numberOfPages) =>
                        !string.IsNullOrWhiteSpace(title) &&
                        !string.IsNullOrWhiteSpace(author) &&
                        int.TryParse(numberOfPages, out int result) &&
                        result > 0)
                .Subscribe(can => CanAddBook = can);

            AddBookCommand = ReactiveCommand.Create<Unit, Unit>(_ =>
            {
                if (string.IsNullOrWhiteSpace(Genre))
                    Genre = "Без жанра";

                if (string.IsNullOrWhiteSpace(Isbn))
                    Isbn = "Неизвестно";

                _library.AddItem(new Book(Title, Author, int.Parse(NumberOfPages), Genre, Isbn));
                CloseRequested?.Invoke();
                return Unit.Default;
            });
        }

        [ReactiveCommand]
        public void CloseWindowView()
        {
            CloseRequested?.Invoke();
        }
    }
}