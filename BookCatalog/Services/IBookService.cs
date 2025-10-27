using BookCatalog.Dtos;
using BookCatalog.Models;
using System.Collections.Generic;

namespace BookCatalog.Services
{
    public interface IBookService
    {
        List<BookDto> GetAllBooks(int? publicationYear = null, string? sortBy = null);
        List<BookDto> GetBooksByAuthor(int authorId);
        BookDto AddBook(Book book);
    }
}