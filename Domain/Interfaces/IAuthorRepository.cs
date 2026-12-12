using Domain.Models;

namespace Domain.Interfaces;

public interface IAuthorRepository
{
    Task <Author?> GetById(int id);
    Task Add(Author author);
    Task Update(Author author);
    Task Delete(int id);
    Task<List<Author>> GetAll();
    Task AddAuthorAsync(Author author);

}
