using BookCatalog.Models;

namespace BookCatalog.Repository
{
    public class BookRepository : IBookRepository
    {
        private readonly List<Book> _books;

        public BookRepository(List<Book> books)
        {
            _books = books;
        }
        public IEnumerable<Book> GetAll() => _books;

        public IEnumerable<Book> GetByAuthorId(int authorId) => _books.Where(b => b.AuthorID == authorId);

        public Book Add(Book book)
        {
            int newId = _books.Any() ? _books.Max(b => b.ID) + 1 : 1;
            book.ID = newId;
            _books.Add(book);
            return book;
        }
    }
}
