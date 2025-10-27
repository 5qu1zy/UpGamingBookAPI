using BookCatalog.Dtos;
using BookCatalog.Models;
using BookCatalog.Services;
using Microsoft.AspNetCore.Mvc;

namespace BookCatalog.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBookService _bookService;

        public BooksController(IBookService bookService)
        {
            _bookService = bookService;
        }

        [HttpGet]
        public ActionResult<List<BookDto>> GetAllBooks()
        {
            return Ok(_bookService.GetAllBooks());
        }

        [HttpGet("author/{authorId}")]
        public ActionResult<List<BookDto>> GetBooksByAuthor(int authorId)
        {
            var books = _bookService.GetBooksByAuthor(authorId);
            if (!books.Any())
                return NotFound($"Author with ID {authorId} not found or has no books.");
            return Ok(books);
        }

        [HttpPost]
        public ActionResult<BookDto> AddBook(Book book)
        {
            try
            {
                var addedBook = _bookService.AddBook(book);
                return CreatedAtAction(nameof(AddBook), new { id = addedBook.ID }, addedBook);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}