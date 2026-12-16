using System;
using System.Reactive;
using ReactiveUI;
using ReactiveUI.SourceGenerators;
using ReactiveUI.Binding;
using System.Reactive.Linq;

namespace BookTrack.ViewModels
{
    public partial class AddBookViewModel : ReactiveObject, IDisposable
    {
        [Reactive]
        public partial string Title { get; set; } = string.Empty;
        [Reactive]
        public partial string Author { get; set; } = string.Empty;
        [Reactive]
        public partial string NumberOfPages { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string Isbn { get; set; } = string.Empty;
        private readonly Library _library;
        public  event Action? CloseRequested;
        [Reactive]
        public partial bool CanAddBook { get; set; }
        public ReactiveCommand<Unit, Unit> AddBookCommand { get; }
        private IDisposable? _subscription;
        public AddBookViewModel(Library library)
        {
            _library = library;

            _subscription = this.WhenAnyValue(vm => vm.Title)
                .CombineLatest(
                    this.WhenAnyValue(vm => vm.Author),
                    this.WhenAnyValue(vm => vm.NumberOfPages),
                    (title, author, numberOfPages) =>
                        !string.IsNullOrWhiteSpace(title) &&
                        !string.IsNullOrWhiteSpace(author) &&
                        int.TryParse(numberOfPages, out int result) &&
                        result > 0)
                .Subscribe(can => CanAddBook = can);

            AddBookCommand = ReactiveCommand.Create<Unit, Unit>(AddBook);
        }

        private Unit AddBook(Unit _)
        {
            if (string.IsNullOrWhiteSpace(Genre))
                Genre = "Без жанра";

            if (string.IsNullOrWhiteSpace(Isbn))
                Isbn = "Неизвестно";

            _library.AddItem(new Book(Title, Author, int.Parse(NumberOfPages), Genre, Isbn));
            CloseRequested?.Invoke();
            return Unit.Default;
        }

        [ReactiveCommand]
        public void CloseWindowView()
        {
            CloseRequested?.Invoke();
        }

        public void Dispose()
        {
            _subscription?.Dispose();
        }
    }
}