using System.ComponentModel.DataAnnotations;

namespace BookDatabaseAPI.DTOs
{
    public class AddBookRequestDTO
    {
        [Required]
        [MaxLength(500, ErrorMessage = "Title is too long.")]
        [MinLength(1, ErrorMessage = "Must have a Title")]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(100, ErrorMessage = "Author is too long.")]
        [MinLength(1, ErrorMessage = "Must have a Author")]
        public string Author { get; set; } = string.Empty;
        public string ISBN { get; set; } = string.Empty;
        public string?  CoverPhoto { get; set; }
        public string? AppUserId { get; set; }
        public string? Status { get; set; } = "Read";
    } // end dto
} // end namespace
