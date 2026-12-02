using System.Text.Json.Serialization;

namespace BookDatabaseAPI.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ISBN { get; set; }

        public string? ImageURL { get; set; }

        // navigation property for user books
        [JsonIgnore]
        public ICollection<UserBooks>? UserBooks { get; set; }
    }
}
