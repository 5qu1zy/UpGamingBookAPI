using BookCatalog.Models;

namespace BookCatalog.Repository
{
    public interface IAuthorRepository
    {
        IEnumerable<Author> GetAll();
        Author? GetById(int id);
        bool Exists(int id);
    }
}
