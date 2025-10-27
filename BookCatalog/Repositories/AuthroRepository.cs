using BookCatalog.Models;

namespace BookCatalog.Repository
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly List<Author> _authors;

        public AuthorRepository(List<Author> authors)
        {
            _authors = authors;
        }

        public IEnumerable<Author> GetAll() => _authors;

        public Author? GetById(int id) => _authors.FirstOrDefault(a => a.ID == id);

        public bool Exists(int id) => _authors.Any(a => a.ID == id);
    }
}
