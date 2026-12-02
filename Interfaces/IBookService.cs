using BookDatabaseAPI.DTOs;
using BookDatabaseAPI.Helpers;
using BookDatabaseAPI.Models;

namespace BookDatabaseAPI.Interfaces
{
    public interface IBookService
    {
        Task<List<UserBooks>> GetAllBooks(BookQueryObject query, string userid);
        Task<Book?> GetBookById(int id);
        Task<Book?> GetBookByIdNoTracking(int id);
        Task<UserBooks?> GetUserBookById(int id);
        Task<UserBooks?> GetUserBookByIdNoTracking(int id);
        Task<NewBookResult> CreateBook(AddBookRequestDTO bookDto);
        //Task<UserBooks> CreateUserBook(UserBooks userBook);
        Task<NewBookResult> UpdateUserBook(int id, UpdateBookDto bookDto);
        Task<UserBooks?> DeleteUserBook(int id);

    } // end interface
} // end namespace
