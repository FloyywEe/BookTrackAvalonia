using System;
using System.Text.Json.Serialization;

namespace BookTrack
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$discriminator")]
    [JsonDerivedType(typeof(Book), typeDiscriminator: "book")]
    [JsonDerivedType(typeof(Magazine), typeDiscriminator: "magazine")]
    [JsonDerivedType(typeof(Comic), typeDiscriminator: "comic")]
    public interface ILibraryItem
    {
        string Title { get; }
    }
}
