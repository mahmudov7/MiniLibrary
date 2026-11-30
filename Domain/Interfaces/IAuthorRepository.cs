using Domain.Models;

namespace Domain.Interfaces;

public interface IAuthorRepository
{
    Author? GetById(int id);
    void Add(Author author);
    void Update(Author author);
    void Delete(int id);
    List<Author> GetAll();
}
