using System;
using System.Text.Json.Serialization;


namespace BookTrack
{
    public class Magazine : ILibraryItem
    {
        public string Title { get; private set; }
        public int IssueNumber { get; private set; }
        public DateTime ReleaseDate { get; private set; }

        [JsonConstructor]
        public Magazine(string title, int issueNumber, DateTime releaseDate)
        {
            Title = title;
            IssueNumber = issueNumber;
            ReleaseDate = releaseDate;
        }
    }
}
