using ReactiveUI.SourceGenerators;
using System;
using System.Reactive;
using System.Reactive.Linq;
using ReactiveUI.Binding;
using ReactiveUI;

namespace BookTrack.ViewModels
{
    public partial class AddMagazineViewModel : ReactiveObject, IDisposable
    {
        [Reactive]
        public partial string Title { get; set; } = string.Empty;
        [Reactive]
        public partial string IssueNumber { get; set; } = string.Empty;
        public DateTimeOffset ReleaseDate { get; set; } = DateTimeOffset.Now.Date;
        public DateTimeOffset MaxDate { get; } = DateTimeOffset.Now.Date;
        public DateTimeOffset MinDate { get; } = DateTimeOffset.Parse("2000-01-01");
        [Reactive]
        public partial bool CanAddMagazine { get; set; }
        public event Action? CloseRequested;
        private readonly Library _library;
        public ReactiveCommand<Unit, Unit> AddMagazineCommand { get;  }
        private IDisposable? _subscription;

        public AddMagazineViewModel(Library library)
        {
            _library = library;

             _subscription = this.WhenAnyValue(vm => vm.Title)
                .CombineLatest(
                this.WhenAnyValue(vm => vm.IssueNumber),
                (title, issueNumber) =>
                    !string.IsNullOrWhiteSpace(title) &&
                    int.TryParse(issueNumber, out int result) &&
                    result > 0)
                .Subscribe(can => CanAddMagazine = can);
            
            AddMagazineCommand = ReactiveCommand.Create<Unit, Unit>(AddMagazine);
        }

        private Unit AddMagazine(Unit _)
        {
            _library.AddItem(new Magazine(Title, int.Parse(IssueNumber), ReleaseDate.DateTime));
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
