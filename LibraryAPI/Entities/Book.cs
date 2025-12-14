using System;
using System.Text.Json.Serialization;

namespace LibraryApi.Entities
{
    public class Book
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        [JsonIgnore]
        public Guid AuthorId { get; set; }
        public Author? Author { get; set; }
        public bool IsAvailable { get; set; } = true;
        [JsonConverter(typeof(DateOnlyJsonConverter))]
        public DateTime PublishedDate { get; set; } = DateTime.MinValue;
    }
}
