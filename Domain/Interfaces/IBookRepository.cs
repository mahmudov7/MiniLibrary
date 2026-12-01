using Domain.Models;

namespace Domain.Interfaces;

public interface IBookRepository
{
    Task<Book?> GetById(int id);
    Task Add(Book book);
    Task Update(Book book);
    Task Delete(int id);
    Task<List<Book>> GetAll();
}
