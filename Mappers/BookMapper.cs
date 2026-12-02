using BookDatabaseAPI.DTOs;
using BookDatabaseAPI.Models;

namespace BookDatabaseAPI.Mappers
{
    public static class BookMapper
    { 
        public static UserBookDTO ToUserBookDTO(this UserBooks bookModel)
        {
            return new UserBookDTO
            {
                Id = bookModel.Id,
                BookId = bookModel.Book.Id,
                Book = bookModel.Book,
                UserId = bookModel.AppUserId,
                Status = bookModel.Status
            };
        } // end method

        public static BookDTO ToBookDTO(this Book book) 
        {
            return new BookDTO
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                ImageUrl = book.ImageURL
            };
        } // end method


    } // end class
} // end namespace
