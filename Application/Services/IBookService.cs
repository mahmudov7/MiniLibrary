using Application.DTOs;

namespace Application.Services;

public interface IBookService
{
    Task<BookDto?> GetById(int id);
    Task Add(AddBook book);
    Task Update(BookDto book);
    Task Delete(int id);
    Task<List<BookDto>> GetAll();
}
