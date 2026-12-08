using ReactiveUI.SourceGenerators;
using System;
using System.Reactive;
using System.Reactive.Linq;
using ReactiveUI.Binding;
using ReactiveUI;

namespace BookTrack.ViewModels
{
    public partial class AddMagazineViewModel : ReactiveObject
    {
        [Reactive]
        public partial string Title { get; set; } = string.Empty;
        [Reactive]
        public partial string IssueNumber { get; set; } = string.Empty;
        [Reactive]
        public partial DateTimeOffset ReleaseDate { get; set; } = DateTimeOffset.Now.Date;
        [Reactive]
        public partial DateTimeOffset MaxDate { get; set; } = DateTimeOffset.Now.Date;
        [Reactive]
        public partial DateTimeOffset MinDate { get; set; } = DateTimeOffset.Parse("2000-01-01");
        [Reactive]
        public partial bool CanAddMagazine { get; set; }
        public event Action? CloseRequested;
        private readonly Library _library;
        public ReactiveCommand<Unit, Unit> AddMagazineCommand { get;  }

        public AddMagazineViewModel(Library library)
        {
            _library = library;

            this.WhenAnyValueUnsafe(vm => vm.Title)
                .CombineLatest(
                this.WhenAnyValueUnsafe(vm => vm.IssueNumber),
                (title, issueNumber) =>
                    !string.IsNullOrWhiteSpace(title) &&
                    int.TryParse(issueNumber, out int result) &&
                    result > 0)
                .Subscribe(can => CanAddMagazine = can);
            
            AddMagazineCommand = ReactiveCommand.Create<Unit, Unit>(_ =>
            {
                _library.AddItem(new Magazine(Title, int.Parse(IssueNumber), ReleaseDate.DateTime));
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
