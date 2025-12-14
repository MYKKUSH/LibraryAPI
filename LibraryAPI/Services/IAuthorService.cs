using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LibraryApi.Entities;

namespace LibraryApi.Services
{
    public interface IAuthorService
    {
        Task<IEnumerable<Author>> GetAllAsync();
        Task<Author?> GetByIdAsync(Guid id);
        Task<Author> CreateAsync(Author author);
        Task<bool> UpdateAsync(Author author);
        Task<bool> DeleteAsync(Guid id);
    }
}
