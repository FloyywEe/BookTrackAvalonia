using System;
using ReactiveUI;
using ReactiveUI.SourceGenerators;
using ReactiveUI.Binding;
using System.Reactive;
using System.Reactive.Linq;


namespace BookTrack.ViewModels
{
    public partial class AddComicViewModel : ReactiveObject, IDisposable
    {
        [Reactive]
        public partial string Title { get; set; } = string.Empty;
        [Reactive]
        public partial string Illustrator { get; set; } = string.Empty;
        [Reactive]
        public partial string Number { get; set; } = string.Empty;
        private readonly Library _library;
        public event Action? CloseRequested;
        [Reactive]
        public partial bool CanAddComic { get; set; }
        public ReactiveCommand<Unit, Unit> AddComicCommand { get; }
        private IDisposable? _subscription;

        public AddComicViewModel(Library library)
        {
            _library = library;
            _subscription = this.WhenAnyValue(vm => vm.Title)
                .CombineLatest(
                    this.WhenAnyValue(vm => vm.Illustrator),
                    this.WhenAnyValue(vm => vm.Number),
                    (title, illustrator, number) =>
                        !string.IsNullOrWhiteSpace(title) &&
                        !string.IsNullOrWhiteSpace(illustrator) &&
                        int.TryParse(number, out int result) &&
                        result > 0)
                .Subscribe(can => CanAddComic = can);

            AddComicCommand = ReactiveCommand.Create<Unit, Unit>(AddComic);
        }

        private Unit AddComic(Unit _)
        {
            _library.AddItem(new Comic(Title, Illustrator, int.Parse(Number)));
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
