using Application.DTOs;

namespace Application.Services;

public interface IAuthorService
{
    Task <AuthorDto?> GetById(int id);
    Task Add(AddAuthor dto);
    Task Update(AuthorDto author);
    Task Delete(int id);
    Task<List<AuthorDto>> GetAll();
}
