using BookDatabaseAPI.DTOs;
using BookDatabaseAPI.Helpers;
using BookDatabaseAPI.Interfaces;
using BookDatabaseAPI.Mappers;
using BookDatabaseAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace BookDatabaseAPI.Controllers
{
    [Route("api/book")]
    [ApiController]
    public class BookController : ControllerBase
    {
        private readonly IBookService _bookRepo;
        private readonly UserManager<AppUser> _userManager;

        public BookController(IBookService bookRepo, UserManager<AppUser> userManager) 
        { 
            _bookRepo = bookRepo;
            _userManager = userManager;
        } // end constructor

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> GetAll([FromQuery] BookQueryObject query)
        {
            // check model state
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            } // end if

            var userId = _userManager.GetUserId(User); // get user id

            //validate user id
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized("User not found.");
            } // end if

            var books = await _bookRepo.GetAllBooks(query, userId);

            var bookDto = books.Select(b => b.ToUserBookDTO());

            return Ok(bookDto);
        } // end get all method

        [HttpGet("getBook/{id:int}")]
        [Authorize]
        public async Task<IActionResult> GetBookById([FromRoute] int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            } // end model validation

            var book = await _bookRepo.GetBookById(id);

            if (book == null)
            {
                return NotFound();
            }
            
            return Ok(book.ToBookDTO());
        } // end method

        [HttpGet("getUserBook/{id:int}")]
        public async Task<IActionResult> GetUserBookById([FromRoute] int id)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest("User Book not found");
            } // end model validation

            var book  = await _bookRepo.GetUserBookById(id);

            if (book == null)
            {
                return NotFound();
            }

            return Ok(book.ToUserBookDTO());
        } // end method get userbook

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddBook([FromForm] AddBookRequestDTO bookDto)
        {
            if (!ModelState.IsValid) { return BadRequest(ModelState); }

            var userId = _userManager.GetUserId(User);

            //validate user id
            if (string.IsNullOrWhiteSpace(userId))
            {
                return Unauthorized("User not found.");
            } // end if

            bookDto.AppUserId = userId;

            var book = await _bookRepo.CreateBook(bookDto);

            return Ok(book);

        } // end add book method

        [HttpPut]
        [Route("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Update([FromRoute] int id, [FromForm] UpdateBookDto bookDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            } // end modelstate validation

            var bookModel = await _bookRepo.UpdateUserBook(id, bookDto);

            if (bookModel == null) { return NotFound(); }

            return Ok(bookModel);
        } // end method

        [HttpDelete]
        [Route("{id:int}")]
        [Authorize]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            } // end validation

            var userBook = await _bookRepo.DeleteUserBook(id);

            if (userBook == null) { return NotFound(); }

            return NoContent();
        } // end delete user book method
    } // end controller

} // end namespace
