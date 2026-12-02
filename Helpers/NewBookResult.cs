using BookDatabaseAPI.Models;

namespace BookDatabaseAPI.Helpers
{
    public class NewBookResult
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public Book? Book { get; set; }

    } // end class
} // end namespace
