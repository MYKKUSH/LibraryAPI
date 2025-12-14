using LibraryApi.Repositories;
using LibraryApi.Entities;

namespace LibraryApi.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly IAuthorRepository _repo;

        public AuthorService(IAuthorRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Author>> GetAllAsync() => await _repo.GetAllAsync();

        public async Task<Author?> GetByIdAsync(Guid id) => await _repo.GetByIdAsync(id);

        public async Task<Author> CreateAsync(Author author)
        {
            author.Id = Guid.NewGuid();
            await _repo.AddAsync(author);
            return author;
        }

        public async Task<bool> UpdateAsync(Author author)
        {
            return await _repo.UpdateAsync(author);
        }

        public async Task<bool> DeleteAsync(Guid id) => await _repo.DeleteAsync(id);
    }
}
