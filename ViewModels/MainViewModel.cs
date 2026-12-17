using System;
using System.Collections.ObjectModel;
using ReactiveUI.SourceGenerators;

namespace BookTrack.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly Library _library;

    public Book? SelectedBook { get; set; }
    public Magazine? SelectedMagazine { get; set; }
    public Comic? SelectedComic { get; set; }
    public ObservableCollection<Book> Books { get; }
    public ObservableCollection<Magazine> Magazines { get; }
    public ObservableCollection<Comic> Comics { get; }
    public event Action? AddBookWindowRequested;
    public event Action? AddMagazineWindowRequested;
    public event Action? AddComicWindowRequested;
    public event Action? ExportLibraryRequested;
    public event Action? ImportLibraryRequested;

    public MainViewModel(Library library)
    {
        _library = library;
        Books = new ObservableCollection<Book>();
        Magazines = new ObservableCollection<Magazine>();
        Comics = new ObservableCollection<Comic>();
        _library.ItemAdded += OnItemAdded;
        _library.ItemRemoved += OnItemRemoved;
        _library.ItemsImported += OnItemsImported;
        OnItemsImported();
    }

    private void OnItemAdded(ILibraryItem item)
    {
        AddItemToCollection(item);
    }
    
    private void OnItemRemoved(ILibraryItem item)
    {
        if (item is Book book)
            Books.Remove(book);
        else if (item is Magazine magazine)
            Magazines.Remove(magazine);
        else if (item is Comic comic)
            Comics.Remove(comic);
    }

    private void OnItemsImported()
    {
        Books.Clear();
        Magazines.Clear();
        Comics.Clear();
        foreach (var el in _library.Items)
        {
            AddItemToCollection(el);
        }
    }

    private void AddItemToCollection(ILibraryItem item)
    {
        if (item is Book book)
            Books.Add(book);
        else if (item is Magazine magazine)
            Magazines.Add(magazine);
        else if (item is Comic comic)
            Comics.Add(comic);
    }

    [ReactiveCommand]
    public void RemoveItem(string type)
    {
        switch (type)
        {
            case "Book":
                if (SelectedBook != null)
                    _library.RemoveItem(SelectedBook);
                break;
            case "Magazine":
                if (SelectedMagazine != null)
                    _library.RemoveItem(SelectedMagazine);
                break;
            case "Comic":
                if (SelectedComic != null)
                    _library.RemoveItem(SelectedComic);
                break;
        }
    }

    [ReactiveCommand]
    public void Sort()
    {
        _library.Sort(false);
    }

    [ReactiveCommand]
    public void OpenExportFilePicker()
    {
        ExportLibraryRequested?.Invoke();
    }

    [ReactiveCommand]
    public void OpenImportFilePicker()
    {
        ImportLibraryRequested?.Invoke();
    }

    [ReactiveCommand]
    public void OpenAddBookView()
    {
        AddBookWindowRequested?.Invoke();
    }

    [ReactiveCommand]
    public void OpenAddMagazineView()
    {
        AddMagazineWindowRequested?.Invoke();
    }

    [ReactiveCommand]
    public void OpenAddComicView()
    {
        AddComicWindowRequested?.Invoke();
    }

    public override void Dispose()
    {
        _library.ItemAdded -= OnItemAdded;
        _library.ItemRemoved -= OnItemRemoved;
        _library.ItemsImported -= OnItemsImported;

        base.Dispose();
    }
}