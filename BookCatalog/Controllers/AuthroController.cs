using BookCatalog.Models;
using BookCatalog.Repository;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace BookCatalog.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthorController : ControllerBase
    {
        private readonly IAuthorRepository _authorRepository;

        public AuthorController(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository;
        }

        [HttpGet]
        public ActionResult<List<Author>> GetAllAuthors()
        {
            var authors = _authorRepository.GetAll();
            return Ok(authors);
        }

        [HttpGet("{id}")]
        public ActionResult<Author> GetAuthorById(int id)
        {
            var author = _authorRepository.GetById(id);
            if (author == null)
                return NotFound($"Author with ID {id} not found.");
            return Ok(author);
        }
    }
}