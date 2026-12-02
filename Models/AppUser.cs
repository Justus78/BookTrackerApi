using Microsoft.AspNetCore.Identity;

namespace BookDatabaseAPI.Models
{
    public class AppUser : IdentityUser
    {
        // navigation property for user books
        public ICollection<UserBooks> UserBooks { get; set; }   
    }
}
