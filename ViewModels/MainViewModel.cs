using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Reflection.PortableExecutable;

namespace BookTrack.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly Library _library;

    [ObservableProperty]
    private Book? _selectedBook;
    [ObservableProperty]
    private Magazine? _selectedMagazine;
    [ObservableProperty]
    private Comic? _selectedComic;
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
        if (item is Book book)
            Books.Add(book);
        else if (item is Magazine magazine)
            Magazines.Add(magazine);
        else if (item is Comic comic)
            Comics.Add(comic);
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
            if (el is Book book)
                Books.Add(book);
            else if (el is Magazine magazine)
                Magazines.Add(magazine);
            else if (el is Comic comic)
                Comics.Add(comic);
        }
    }

    [RelayCommand]
    public void RemoveItem(string type)
    {
        switch (type)
        {
            case "Book":
                if (_selectedBook != null)
                    _library.RemoveItem(_selectedBook);
                break;
            case "Magazine":
                if (_selectedMagazine != null)
                    _library.RemoveItem(_selectedMagazine);
                break;
            case "Comic":
                if (_selectedComic != null)
                    _library.RemoveItem(_selectedComic);
                break;
        }
    }

    [RelayCommand]
    public void Sort()
    {
        _library.Sort(false);
    }

    [RelayCommand]
    public void OpenExportFilePicker()
    {
        ExportLibraryRequested?.Invoke();
    }

    [RelayCommand]
    public void OpenImportFilePicker()
    {
        ImportLibraryRequested?.Invoke();
    }

    [RelayCommand]
    public void OpenAddBookView()
    {
        AddBookWindowRequested?.Invoke();
    }

    [RelayCommand]
    public void OpenAddMagazineView()
    {
        AddMagazineWindowRequested?.Invoke();
    }

    [RelayCommand]
    public void OpenAddComicView()
    {
        AddComicWindowRequested?.Invoke();
    }
}