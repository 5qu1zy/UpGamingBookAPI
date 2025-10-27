using BookCatalog.Data;
using BookCatalog.Dtos;
using BookCatalog.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BookCatalog.Services
{
    public class BookService : IBookService
    {
        public List<BookDto> GetAllBooks(int? publicationYear = null, string? sortBy = null)
        {
            var books = DataStore.Books.AsEnumerable();

            // Filter by publication year if provided
            if (publicationYear.HasValue)
                books = books.Where(b => b.PublicationYear == publicationYear.Value);

            // Map to DTO
            var bookDtos = books.Select(b => new BookDto
            {
                ID = b.ID,
                Title = b.Title,
                PublicationYear = b.PublicationYear,
                AuthorName = DataStore.Authors.FirstOrDefault(a => a.ID == b.AuthorID)?.Name ?? "Unknown"
            });

            // Sort by title if requested
            if (!string.IsNullOrWhiteSpace(sortBy) && sortBy.ToLower() == "title")
                bookDtos = bookDtos.OrderBy(b => b.Title);

            return bookDtos.ToList();
        }

        public List<BookDto> GetBooksByAuthor(int authorId)
        {
            var author = DataStore.Authors.FirstOrDefault(a => a.ID == authorId);
            if (author == null) return new List<BookDto>();

            return DataStore.Books
                .Where(b => b.AuthorID == authorId)
                .Select(b => new BookDto
                {
                    ID = b.ID,
                    Title = b.Title,
                    PublicationYear = b.PublicationYear,
                    AuthorName = author.Name
                })
                .ToList();
        }

        public BookDto AddBook(Book book)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(book.Title))
                throw new ArgumentException("Title cannot be empty.");
            if (book.PublicationYear > DateTime.Now.Year)
                throw new ArgumentException("PublicationYear cannot be in the future.");
            if (!DataStore.Authors.Any(a => a.ID == book.AuthorID))
                throw new ArgumentException("AuthorID does not exist.");

            // Generate new ID safely
            book.ID = DataStore.Books.Any() ? DataStore.Books.Max(b => b.ID) + 1 : 1;
            DataStore.Books.Add(book);

            return new BookDto
            {
                ID = book.ID,
                Title = book.Title,
                PublicationYear = book.PublicationYear,
                AuthorName = DataStore.Authors.First(a => a.ID == book.AuthorID).Name
            };
        }
    }
}