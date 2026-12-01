using System;
using System.Collections.Generic;


namespace BookTrack
{
    internal class LibraryItemComparer : IComparer<ILibraryItem>
    {
        private bool _sortDescending;

        public LibraryItemComparer(bool sortDescending)
        {
            _sortDescending = sortDescending;
        }
        public int Compare(ILibraryItem x, ILibraryItem y)
        {
            if (x is Book xBook && y is Book yBook)
            {
                int result = string.Compare(xBook.Author, yBook.Author, StringComparison.OrdinalIgnoreCase);

                if (result == 0)
                    result = string.Compare(xBook.Title, yBook.Title, StringComparison.OrdinalIgnoreCase);

                return _sortDescending ? -result : result;
            }

            if (x is Magazine xMagazine && y is Magazine yMagazine)
            {
                int result = DateTime.Compare(xMagazine.ReleaseDate, yMagazine.ReleaseDate);

                if (result == 0)
                    result = string.Compare(xMagazine.Title, yMagazine.Title, StringComparison.OrdinalIgnoreCase);

                return _sortDescending ? -result : result;
            }

            if (x is Comic xComic && y is Comic yComic)
            {
                int result = string.Compare(xComic.Illustrator, yComic.Illustrator, StringComparison.OrdinalIgnoreCase);

                if (result == 0)
                    result = string.Compare(xComic.Title, yComic.Title, StringComparison.OrdinalIgnoreCase);

                return _sortDescending ? -result : result;
            }

            return 0;
        }
    }
}
