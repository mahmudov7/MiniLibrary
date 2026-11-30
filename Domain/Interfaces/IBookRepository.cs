using Domain.Models;

namespace Domain.Interfaces;

public interface IBookRepository
{
    Book? GetById(int id);
    void Add(Book book);
    void Update(Book book);
    void Delete(int id);
    List<Book> GetAll();
}
