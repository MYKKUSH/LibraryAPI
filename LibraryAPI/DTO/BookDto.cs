using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryApi.DTO
{
    public class BookDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public Guid AuthorId { get; set; }

        public bool IsAvailable { get; set; } = true;

        [JsonConverter(typeof(DateOnlyJsonConverter))] 
        public DateTime PublishedDate { get; set; } = DateTime.MinValue;
    }
}
