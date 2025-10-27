using BookCatalog.Models;

namespace BookCatalog.Repository
{
    public interface IBookRepository
    {
        IEnumerable<Book> GetAll();
        IEnumerable<Book> GetByAuthorId(int authorId);
        Book Add(Book book);
    }
}
