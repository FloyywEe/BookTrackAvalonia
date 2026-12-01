using System;
using System.Text.Json.Serialization;

namespace BookTrack
{
    public class Book : ILibraryItem
    {
        public string Title { get; private set; }
        public string Author { get; private set; }
        public int NumberOfPages { get; private set; }
        public string Genre { get; private set; }
        public string ISBN { get; private set; }

        [JsonConstructor]
        public Book(string title, string author, int numberOfPages, string genre, string isbn)
        {
            Title = title;
            Author = author;
            NumberOfPages = numberOfPages;
            Genre = genre;
            ISBN = isbn;
        }
    }
}
