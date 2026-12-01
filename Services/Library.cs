using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;


namespace BookTrack
{
    public class Library
    {
        private readonly List<ILibraryItem> _library;
        private JsonSerializerOptions _jsonOption = new JsonSerializerOptions();
        public event Action<ILibraryItem>? ItemAdded;
        public event Action<ILibraryItem>? ItemRemoved;
        public event Action? ItemsImported;
        private readonly ReadOnlyCollection<ILibraryItem> _items;
        public IReadOnlyCollection<ILibraryItem> Items => _items;
        public Library()
        {
            _library = new List<ILibraryItem>();
            _items = _library.AsReadOnly();
            _jsonOption.WriteIndented = true;
        }

        
        public void AddItem(ILibraryItem item)
        {
            _library.Add(item);
            ItemAdded?.Invoke(item);
        }

        public bool RemoveItem<T>(string title) where T : class, ILibraryItem
        {
            var itemToRemove = _library.FirstOrDefault(x => x is T && string.Equals(x.Title, title, StringComparison.OrdinalIgnoreCase));

            if (itemToRemove == null)
                return false;

            if (!_library.Remove(itemToRemove))
                return false;

            ItemRemoved?.Invoke(itemToRemove);
            return true;
        }

        public bool RemoveItem<T>(int number) where T : class, ILibraryItem
        {
            var itemsOfType = _library.OfType<T>().ToList();

            if (number > itemsOfType.Count || number <= 0)
                return false;

            var itemToRemove = itemsOfType[number - 1];

            if (!_library.Remove(itemToRemove))
                return false;

            ItemRemoved?.Invoke(itemToRemove);
            return true;
        }
        public bool RemoveItem(ILibraryItem item)
        {
            if (!_library.Remove(item))
                return false;

            ItemRemoved?.Invoke(item);
            return true;
        }

        public void Sort(bool sortDescending)
        {
            var sortedLibrary = _library
                .OrderBy(x => x.GetType().Name)
                .ThenBy(x => x, new LibraryItemComparer(sortDescending))
                .ToList();
            _library.Clear();
            _library.AddRange(sortedLibrary);
            ItemsImported?.Invoke();
        }

        public void Export(Stream stream)
        {
            JsonSerializer.Serialize(stream, _library, _jsonOption);
        }

        public void Import(Stream stream)
        {
            List<ILibraryItem> importedLibrary = JsonSerializer.Deserialize<List<ILibraryItem>>(stream, _jsonOption);
            if (importedLibrary == null)
            {
                return;
            }
            _library.Clear();
            _library.AddRange(importedLibrary);
            ItemsImported?.Invoke();
        }
    }
}
