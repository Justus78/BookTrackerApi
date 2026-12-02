namespace BookDatabaseAPI.Models
{
    public class UserBooks
    {
        public int Id { get; set; }

        // foreign key for user
        public string? AppUserId { get; set; } 
        // navigation prop for user
        public AppUser? AppUser { get; set; }

        //foreign key for book
        public int? BookId { get; set; }
        // navigation property for book
        public Book? Book { get; set; }

        public string? Status { get; set; }
    }
}
