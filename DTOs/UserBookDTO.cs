using BookDatabaseAPI.Models;

namespace BookDatabaseAPI.DTOs
{
    public class UserBookDTO
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public Book Book { get; set; } = new Book();    
        public string UserId { get; set; } = string.Empty;        
        public string Status { get; set; } = "Unread";


    } // end dto
} // end namespace
