using BookDatabaseAPI.Models;

namespace BookDatabaseAPI.Interfaces
{
    public interface ITokenService
    {
        string CreateToken(AppUser appUser);
    }
}
