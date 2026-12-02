using BookDatabaseAPI.Data;
using BookDatabaseAPI.DTOs;
using BookDatabaseAPI.Helpers;
using BookDatabaseAPI.Interfaces;
using BookDatabaseAPI.Models;
using CloudinaryDotNet;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookDatabaseAPI.Repositories
{
    public class BookRepository : IBookService
    {
        private readonly ApplicationDBContext _context;

        public BookRepository(ApplicationDBContext context)
        {
            _context = context; 
        } // end contstructor

        

        public async Task<List<UserBooks>> GetAllBooks(BookQueryObject query, string userid)
        {
            var books = _context.UserBooks.Include(b => b.Book).Where(b => b.AppUserId == userid).AsQueryable();

            if (!string.IsNullOrWhiteSpace(query.Author))
            {
                books = books.Where(b => b.Book.Author.Contains(query.Author));
            } // end if 

            if (!string.IsNullOrWhiteSpace(query.Author))
            {
                books = books.Where(b => b.Book.Title.Contains(query.Title));
            } // end if 

            if (!string.IsNullOrWhiteSpace(query.SortBy))
            {
                if (query.SortBy.Equals("Title", StringComparison.OrdinalIgnoreCase))
                {
                    books = query.IsDescending ? books.OrderByDescending(p => p.Book.Title) : books.OrderBy(p => p.Book.Title);
                } // end if 
            } // end if 

            var skipNumber = (query.PageNumber - 1) * query.PageSize;

            return await books.Skip(skipNumber).Take(query.PageSize).ToListAsync();
        } // end get all books

        public async Task<Book?> GetBookById(int id)
        {
            return await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
        } // end get book by id

        public async Task<Book?> GetBookByIdNoTracking(int id)
        {
            return await _context.Books.AsNoTracking().FirstOrDefaultAsync(b => b.Id == id);
        } // end get by id no tracking

        public async Task<UserBooks?> GetUserBookById(int id)
        {
            return await _context.UserBooks.Include(b => b.Book).FirstOrDefaultAsync(ub => ub.Id == id);
        } // end method

        public async Task<UserBooks?> GetUserBookByIdNoTracking(int id)
        {
            return await _context.UserBooks.AsNoTracking().FirstOrDefaultAsync(ub => ub.Id == id);
        } // end method


        public async Task<NewBookResult> CreateBook(AddBookRequestDTO bookDto)
        {
            //////// still need to add cloudinary to hold images /////////

            Book? book = new Book();

            //check if the book is in the database with ISBN
            if (!string.IsNullOrWhiteSpace(bookDto.ISBN))
            {
                book = await _context.Books.FirstOrDefaultAsync(b => b.ISBN == bookDto.ISBN);
            }

            // fallback to double check books for same title and author
            if (book == null)
            {
                book = await _context.Books.FirstOrDefaultAsync( b => 
                    b.Title.ToLower() == bookDto.Title.ToLower() &&
                    b.Author.ToLower() == bookDto.Author.ToLower()
                    );
            }

            // if not found, add the new book
            if (book == null)
            {
                book = new Book
                {
                    Title = bookDto.Title,
                    Author = bookDto.Author,
                    ISBN = bookDto.ISBN,   
                    ImageURL = bookDto.CoverPhoto
                };

                await _context.Books.AddAsync(book);
                await _context.SaveChangesAsync();
            }


            // create book if it doesnt exist in DB

            // then check if user already has the book by checking user id and book id

            // Check if this user already has this book
            var alreadyExists = await _context.UserBooks.AnyAsync(ub =>
                ub.AppUserId == bookDto.AppUserId && ub.BookId == book.Id);

            if (alreadyExists)
            {
                return new NewBookResult
                {
                    Success = false,
                    Message = "User alread has this book",
                    Book = null
                };
            }


            // add the user book
            var userBook = new UserBooks
            {
                AppUserId = bookDto.AppUserId,
                BookId = book.Id,
                Status = bookDto.Status,
            };

            await _context.UserBooks.AddAsync(userBook);
            await _context.SaveChangesAsync();

            // return ok userbook
            return new NewBookResult
            {
                Success = true,
                Message = "Book added for the user.",
                Book = book
            };
            
        } // end method

        //public Task<UserBooks> CreateUserBook(UserBooks userBook)
        //{
        //    throw new NotImplementedException();
        //}

        public async Task<NewBookResult?> UpdateUserBook(int id, UpdateBookDto bookDto)
        {
            var userBook = await _context.UserBooks.FirstOrDefaultAsync(ub => ub.Id == id);

            if (userBook == null)
            {
                return null;
            }

            userBook.Status = bookDto.Status;

            await _context.SaveChangesAsync();

            return new NewBookResult
            {
                Success = true,
                Message = "User's book updated successfully.",
                Book = userBook.Book
            };

        } // end update

        public async Task<UserBooks?> DeleteUserBook(int id)
        {
            var userBook = _context.UserBooks.FirstOrDefault(ub => ub.Id == id);

            if (userBook == null) 
            {
                return null;
            }

            _context.UserBooks.Remove(userBook);
            await _context.SaveChangesAsync();
            return userBook;
        } // end delete


        // update book
        // update status
        // delete book
    } // end repo
} // end namespace
