namespace BookDatabaseAPI.DTOs
{
    public class BookDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
    } // end DTO
} // end namespace
