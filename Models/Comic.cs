using System;
using System.Text.Json.Serialization;

namespace BookTrack
{
    public class Comic : ILibraryItem
    {
        public string Title { get; private set; }
        public string Illustrator { get; private set; }
        public int Number { get; private set; }

        [JsonConstructor]
        public Comic(string title, string illustrator, int number)
        {
            Title = title;
            Illustrator = illustrator;
            Number = number;
        }
    }
}
