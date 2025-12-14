using LibraryApi.Entities;
using LibraryApi.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LibraryApi.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repo;

        public BookService(IBookRepository repo)
        {
            _repo = repo;
        }

        public async Task<IEnumerable<Book>> GetAllAsync() => await _repo.GetAllAsync();

        public async Task<Book?> GetByIdAsync(Guid id) => await _repo.GetByIdAsync(id);

        public async Task<Book> CreateAsync(Book book)
        {
            book.Id = Guid.NewGuid();
            await _repo.AddAsync(book);
            return book;
        }

        public async Task<bool> UpdateAsync(Book book) => await _repo.UpdateAsync(book);

        public async Task<bool> DeleteAsync(Guid id) => await _repo.DeleteAsync(id);
    }
}
